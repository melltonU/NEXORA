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

using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Linq;
// Поиск больших и одинаковых файлов. Программа ничего не удаляет, только показывает.
partial class MainForm {
    Page files;
    string scanFolder;
    List<string[]> found;   // название, подпись, путь
    string foundNote = "Выбери папку и нажми нужную кнопку. Программа сама ничего не удаляет.";

    readonly FileIndex index = new FileIndex();
    readonly Timer typing = new Timer { Interval = 250 };
    List<FileIndex.Entry> hits;
    int hitsTotal, searchNumber;
    Tile indexTile;

    void BuildFiles() {
        files = NewPage("Файлы", "search");
        files.Search = true;
        typing.Tick += (s, e) => { typing.Stop(); Search(); };
        ui.SearchBox.TextChanged += (s, e) => { typing.Stop(); typing.Start(); };
        ui.Opened += page => {
            if (page != files) return;
            if (!index.Ready) BuildIndex();
            ui.SearchBox.Focus();
        };
        scanFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        FillFiles();
    }

    void FillFiles() {
        files.Tiles.Clear(); files.Actions.Clear();
        Pill_(files, "Выбрать папку", false, () => {
            using (var dialog = new FolderBrowserDialog()) {
                dialog.Description = "Где искать";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                scanFolder = dialog.SelectedPath;
            }
            found = null; FillFiles(); ui.Animate();
        });
        Pill_(files, "Большие файлы", true, () => Scan(false));
        Pill_(files, "Одинаковые файлы", true, () => Scan(true));
        Pill_(files, "Обновить список", false, BuildIndex);
        indexTile = Add(files, "Поиск по всем дискам", IndexText(), 1);
        if (ui.SearchBox.Text.Trim().Length > 0) {
            if (hits == null) return;
            foreach (var e in hits) {
                var path = Path.Combine(e.Folder, e.Name);
                var t = Add(files, e.Name, (e.IsFolder ? "Папка" : SizeText(e.Size)) + "  ·  " + e.Folder, 1);
                t.ButtonText = "Показать";
                t.Act = () => ShowInExplorer(path);
            }
            return;
        }
        Add(files, "Папка для поиска больших и одинаковых: " + scanFolder, foundNote, 1);
        if (found == null) return;
        foreach (var item in found) {
            var path = item[2];
            var t = Add(files, item[0], item[1], 1);
            t.ButtonText = "Показать";
            t.Act = () => ShowInExplorer(path);
        }
    }

    void ShowInExplorer(string path) {
        try { Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"), "/select,\"" + path + "\""); }
        catch (Exception ex) { Status(G.Warn, "Ошибка: " + ex.Message); }
    }

    string IndexText() {
        if (index.Building) return "Составляю список файлов: " + index.Count.ToString("N0") + "...";
        if (!index.Ready) return "Список файлов ещё не составлен";
        if (ui.SearchBox.Text.Trim().Length == 0) return "Начни вводить имя файла. В списке " + index.Count.ToString("N0") + " объектов.";
        return "Найдено: " + hitsTotal.ToString("N0") + (hitsTotal > 100 ? ", показаны первые 100. Уточни запрос." : "");
    }

    async void BuildIndex() {
        if (index.Building) return;
        var task = index.Build(FileIndex.Drives());
        FillFiles(); ui.Animate();
        // счётчик обновляется, пока идёт обход дисков
        while (!task.IsCompleted) {
            await Task.WhenAny(task, Task.Delay(500));
            if (indexTile != null) { indexTile.Sub = IndexText(); ui.Invalidate(); }
        }
        if (task.IsFaulted) Status(G.Warn, "Не удалось составить список: " + task.Exception.GetBaseException().Message);
        Search();
    }

    async void Search() {
        int number = ++searchNumber;
        string query = ui.SearchBox.Text.Trim();
        int total = 0;
        var result = await Task.Run(() => index.Find(query, 100, out total));
        if (number != searchNumber) return; // пока искали, ввели что-то новое
        hits = result; hitsTotal = total;
        FillFiles(); ui.Animate();
    }

    static string SizeText(long bytes) {
        return bytes >= 1L << 30 ? string.Format("{0:N1} ГБ", bytes / 1073741824.0) : string.Format("{0:N1} МБ", bytes / 1048576.0);
    }

    // обход без захода по ссылкам и без остановки на закрытых папках
    static List<FileInfo> AllFiles(string root) {
        var result = new List<FileInfo>();
        var queue = new Stack<DirectoryInfo>();
        queue.Push(new DirectoryInfo(root));
        while (queue.Count > 0) {
            var dir = queue.Pop();
            try {
                foreach (var f in dir.GetFiles())
                    if ((f.Attributes & FileAttributes.ReparsePoint) == 0) result.Add(f);
                foreach (var d in dir.GetDirectories())
                    if ((d.Attributes & FileAttributes.ReparsePoint) == 0) queue.Push(d);
            } catch (Exception) { }
        }
        return result;
    }

    static string Hash(string path) {
        try {
            using (var md5 = MD5.Create()) using (var stream = File.OpenRead(path))
                return BitConverter.ToString(md5.ComputeHash(stream));
        } catch (Exception) { return null; }
    }

    static List<string[]> Biggest(string root) {
        return AllFiles(root).OrderByDescending(f => f.Length).Take(40)
            .Select(f => new[] { f.Name, SizeText(f.Length) + "  ·  " + f.DirectoryName, f.FullName }).ToList();
    }

    // одинаковыми считаются файлы от 1 МБ с равным размером и равной контрольной суммой
    static List<string[]> Duplicates(string root) {
        var list = new List<string[]>();
        var groups = AllFiles(root).Where(f => f.Length >= 1048576).GroupBy(f => f.Length)
            .Where(g => g.Count() > 1).OrderByDescending(g => g.Key);
        int number = 0;
        foreach (var bySize in groups) {
            foreach (var same in bySize.Select(f => new { File = f, Sum = Hash(f.FullName) }).Where(x => x.Sum != null)
                     .GroupBy(x => x.Sum).Where(g => g.Count() > 1)) {
                number++;
                foreach (var x in same)
                    list.Add(new[] { x.File.Name, "Группа " + number + "  ·  " + SizeText(x.File.Length) + "  ·  " + x.File.DirectoryName, x.File.FullName });
            }
            if (list.Count >= 80) break;
        }
        return list;
    }

    async void Scan(bool duplicates) {
        if (ui.Busy) return;
        string folder = scanFolder;
        ui.Busy = true; Status(G.Warn, "Ищу файлы, в большой папке это может занять несколько минут..."); ui.Animate();
        try {
            found = await Task.Run(() => duplicates ? Duplicates(folder) : Biggest(folder));
            foundNote = found.Count == 0 ? "Ничего не найдено" : duplicates
                ? "Файлы из одной группы совпадают по содержимому. Оставь один из них." : "Самые большие файлы сверху.";
            Status(G.Accent2, "Поиск закончен.");
        } catch (Exception ex) { Status(G.Warn, "Ошибка: " + ex.Message); }
        ui.Busy = false; FillFiles(); ui.Animate();
    }
}
