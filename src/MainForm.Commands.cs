using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

partial class MainForm {
    static string Sys32(string file) { return Path.Combine(Environment.SystemDirectory, file); }

    // Программа работает от администратора, поэтому дочерним процессам нельзя доверять
    // переменным пользователя и искать программы в текущей папке
    static ProcessStartInfo Hidden(string file, string args) {
        var p = new ProcessStartInfo(file, args);
        p.UseShellExecute = false; p.CreateNoWindow = true; p.WorkingDirectory = Environment.SystemDirectory;
        string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        p.EnvironmentVariables["SystemRoot"] = windows;
        p.EnvironmentVariables["windir"] = windows;
        p.EnvironmentVariables["ComSpec"] = Sys32("cmd.exe");
        p.EnvironmentVariables["PSModulePath"] = Sys32(@"WindowsPowerShell\v1.0\Modules") + ";" +
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"WindowsPowerShell\Modules");
        p.EnvironmentVariables["NoDefaultCurrentDirectoryInExePath"] = "1";
        return p;
    }

    static string PowerShell(string command) {
        var p = Hidden(Sys32(@"WindowsPowerShell\v1.0\powershell.exe"), "-NoProfile -Command \"" + command + "\"");
        p.RedirectStandardOutput = true;
        using (var proc = Process.Start(p)) {
            string s = proc.StandardOutput.ReadToEnd(); proc.WaitForExit(); return s.Trim();
        }
    }

    // Команды, ошибка которых что-то значит. reg delete, net start/stop не проверяются:
    // они «падают», если значения уже нет или служба уже в нужном состоянии.
    static readonly Regex Checked = new Regex(@"^\s*(cmd /c "")?(reg add|sc config|powercfg /h|powercfg -h|powercfg /setactive)\b",
        RegexOptions.IgnoreCase);

    // Команды из батников выполняются скрытно через временный .cmd в папке Windows.
    // Возвращает список команд, которые завершились с ошибкой.
    static List<string> Execute(string script) {
        var lines = script.Replace("\r", "").Split(new[] { '\n' });
        var commands = new List<string>();
        for (int i = 0; i < lines.Length; i++) {
            if (!Checked.IsMatch(lines[i])) continue;
            commands.Add(lines[i].Trim());
            lines[i] += " || echo @@" + (commands.Count - 1);
        }
        string dir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        string file = Path.Combine(dir, "opt_" + Guid.NewGuid().ToString("N") + ".cmd");
        string text = "@echo off\nsetlocal EnableDelayedExpansion\n" + string.Join("\n", lines) + "\n";
        File.WriteAllText(file, text.Replace("\n", "\r\n"), Encoding.ASCII);
        var failed = new List<string>();
        try {
            var p = Hidden(Sys32("cmd.exe"), "/c \"" + file + "\"");
            p.RedirectStandardOutput = true; p.RedirectStandardInput = true;
            using (var proc = Process.Start(p)) {
                proc.StandardInput.Close(); // чтобы ни одна команда не зависла, ожидая ответа
                // читаем построчно: проводник, запущенный из скрипта, может держать вывод открытым
                proc.OutputDataReceived += (s, e) => {
                    int n;
                    if (e.Data != null && e.Data.StartsWith("@@") && int.TryParse(e.Data.Substring(2).Trim(), out n) &&
                        n >= 0 && n < commands.Count)
                        lock (failed) failed.Add(commands[n]);
                };
                proc.BeginOutputReadLine();
                while (!proc.WaitForExit(200)) { }
                System.Threading.Thread.Sleep(200);
                proc.CancelOutputRead();
            }
        } finally { File.Delete(file); }
        lock (failed) return new List<string>(failed);
    }

    async void Run(string script, string message) {
        if (ui.Busy) return;
        ui.Busy = true; Status(G.Warn, message); ui.Animate();
        string action = message.TrimEnd(new[] { '.' });
        List<string> failed = null;
        try {
            await Task.Run(() => {
                if (script != null) {
                    failed = Execute(script);
                    Journal.Add(action, failed);
                }
                power = PowerShell(Data.PowerQuery);
                installed = PowerShell("Get-AppxPackage -AllUsers | Select-Object -ExpandProperty Name");
                gpu = PowerShell("(Get-CimInstance Win32_VideoController).Name");
                disks = PowerShell(DiskScript);
            });
            ready = true;
            if (failed != null && failed.Count > 0)
                Status(G.Warn, "Не выполнено команд: " + failed.Count + ". Подробности в разделе «Журнал».");
            else
                Status(G.Accent2, "Готово. Часть изменений вступит в силу после перезагрузки.");
        } catch (Exception ex) {
            if (script != null && failed == null) Journal.Add(action, new List<string> { ex.Message });
            Status(G.Warn, "Ошибка: " + ex.Message);
        }
        ui.Busy = false;
        try { FillHome(); FillStartup(); FillJournal(); FillDisks(); ReadAll(); }
        catch (Exception ex) { Status(G.Warn, "Не удалось обновить экран: " + ex.Message); }
    }
}
