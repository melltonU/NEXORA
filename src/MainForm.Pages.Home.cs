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
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

partial class MainForm {
    [StructLayout(LayoutKind.Sequential)]
    struct MemoryStatus { public uint Length, Load; public ulong Total, Free, TotalPage, FreePage, TotalVirtual, FreeVirtual, Extended; }
    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);
    [DllImport("kernel32.dll")] static extern ulong GetTickCount64();

    static string Safe(Func<string> read) { try { return read(); } catch { return "?"; } }

    void FillHome() {
        home.Tiles.Clear(); home.Actions.Clear();
        Pill_(home, "Оптимизировать", true, () => ApplyAllSafe("Оптимизировать"));
        ScriptPill(home, "Очистить мусор", false, Data.Cleanup, CleanWarn);
        Pill_(home, "Обновить", false, () => Run(null, "Обновляю..."));

        int applied = 0, total = 0;
        for (int i = 0; i < Data.Sys.Length; i++) {
            if (i == 7) continue; // UAC не считается оптимизацией
            total++; try { if (!SysOn(i)) applied++; } catch { }
        }
        var score = Add(home, ready ? "Применено твиков: " + applied + " из " + total : "Проверяю...",
            "Подробности в разделе «Оптимизация»", 1);
        score.Height = 90; score.Progress = ready ? (double)applied / total : 0;

        AddMonitorTiles();

        const string NT = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion";
        Add(home, "Система", Safe(() => {
            int build = int.Parse(Reg(NT, "CurrentBuild"));
            return (build >= 22000 ? "Windows 11 " : "Windows 10 ") + Reg(NT, "DisplayVersion") + " (" + build + ")";
        }), 2);
        Add(home, "Время работы", Safe(() => {
            var t = TimeSpan.FromMilliseconds(GetTickCount64());
            return t.Days + " д " + t.Hours + " ч " + t.Minutes + " мин";
        }), 2);
        Add(home, "Процессор", Safe(() => Reg(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0", "ProcessorNameString").Trim()), 2);
        Add(home, "Видеокарта", gpu.Length > 0 ? gpu.Replace("\r", "").Replace("\n", ", ") : "...", 2);

        try {
            var m = new MemoryStatus(); m.Length = (uint)Marshal.SizeOf(typeof(MemoryStatus));
            if (GlobalMemoryStatusEx(ref m)) {
                var c = Add(home, "Оперативная память", string.Format("Занято {0:N1} из {1:N1} ГБ",
                    (m.Total - m.Free) / 1073741824.0, m.Total / 1073741824.0), 2);
                c.Height = 90; c.Progress = 1.0 - (double)m.Free / m.Total;
            }
        } catch (Exception) { Add(home, "Оперативная память", "?", 2); }
        try {
            foreach (var d in DriveInfo.GetDrives()) {
                if (d.DriveType != DriveType.Fixed || !d.IsReady || d.TotalSize == 0) continue;
                var c = Add(home, "Диск " + d.Name.TrimEnd(new[] { '\\' }), string.Format("Свободно {0:N0} из {1:N0} ГБ",
                    d.AvailableFreeSpace / 1073741824.0, d.TotalSize / 1073741824.0), 2);
                c.Height = 90; c.Progress = 1.0 - (double)d.AvailableFreeSpace / d.TotalSize;
            }
        } catch (Exception) { Add(home, "Диски", "?", 2); }
    }
}
