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

using System.Linq;
using System.Threading;

// Список всех файлов и папок на дисках для мгновенного поиска по имени
class FileIndex {
    public class Entry { public string Name, Folder; public long Size; public bool IsFolder; }

    volatile List<Entry> entries = new List<Entry>();
    int count;
    public bool Building { get; private set; }
    public bool Ready { get; private set; }
    public int Count { get { return Ready && !Building ? entries.Count : count; } }

    public static string[] Drives() {
        try {
            return DriveInfo.GetDrives().Where(d => d.DriveType == DriveType.Fixed && d.IsReady)
                .Select(d => d.RootDirectory.FullName).ToArray();
        } catch (Exception) { return new string[0]; }
    }

    public async Task Build(string[] roots) {
        if (Building) return;
        Building = true; count = 0;
        try {
            var result = await Task.Run(() => {
                var list = new List<Entry>(400000);
                foreach (var root in roots) Walk(root, list);
                return list;
            });
            entries = result; Ready = true;
        } finally { Building = false; }
    }

    // ссылки не открываются, закрытые папки пропускаются
    void Walk(string root, List<Entry> list) {
        var queue = new Stack<string>();
        queue.Push(root);
        while (queue.Count > 0) {
            string folder = queue.Pop();
            try {
                foreach (var item in new DirectoryInfo(folder).EnumerateFileSystemInfos()) {
                    bool isFolder = (item.Attributes & FileAttributes.Directory) != 0;
                    var file = item as FileInfo;
                    list.Add(new Entry { Name = item.Name, Folder = folder, IsFolder = isFolder, Size = file == null ? 0 : file.Length });
                    if (isFolder && (item.Attributes & FileAttributes.ReparsePoint) == 0) queue.Push(item.FullName);
                }
            } catch (Exception) { }
            Interlocked.Exchange(ref count, list.Count);
        }
    }

    // все слова запроса должны быть в имени; точные и начинающиеся с запроса идут первыми
    public List<Entry> Find(string query, int limit, out int total) {
        var words = query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var exact = new List<Entry>(); var starts = new List<Entry>(); var other = new List<Entry>();
        total = 0;
        if (words.Length == 0) return exact;
        foreach (var e in entries) {
            bool match = true;
            foreach (var w in words)
                if (e.Name.IndexOf(w, StringComparison.OrdinalIgnoreCase) < 0) { match = false; break; }
            if (!match) continue;
            total++;
            var bucket = string.Equals(e.Name, query, StringComparison.OrdinalIgnoreCase) ? exact
                : e.Name.StartsWith(words[0], StringComparison.OrdinalIgnoreCase) ? starts : other;
            if (bucket.Count < limit) bucket.Add(e);
        }
        return exact.Concat(starts).Concat(other).Take(limit).ToList();
    }
}
