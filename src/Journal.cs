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

// Журнал действий: %LocalAppData%\PCOptimizer\journal.log
static class Journal {
    public class Entry { public string Time, Action, Result; }

    public static readonly string File_ = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PCOptimizer", "journal.log");

    static string Clean(string s) { return s.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' '); }

    // failed == null или пустой список: ошибок не замечено
    public static void Add(string action, List<string> failed) {
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(File_));
            bool ok = failed == null || failed.Count == 0;
            string line = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture) + "\t" + Clean(action) + "\t" +
                (ok ? "Выполнено" : "Не выполнено команд: " + failed.Count);
            var text = new StringBuilder(line).AppendLine();
            if (!ok) foreach (var command in failed) text.Append("\t\t> ").AppendLine(Clean(command));
            File.AppendAllText(File_, text.ToString(), Encoding.UTF8);
        } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    // последние записи, новые сверху
    public static List<Entry> Last(int count) {
        var list = new List<Entry>();
        if (!File.Exists(File_)) return list;
        var lines = File.ReadAllLines(File_, Encoding.UTF8);
        for (int i = lines.Length - 1; i >= 0 && list.Count < count; i--) {
            var p = lines[i].Split(new[] { '\t' });
            if (p.Length >= 3 && p[0].Length > 0) list.Add(new Entry { Time = p[0], Action = p[1], Result = p[2] });
        }
        return list;
    }
}
