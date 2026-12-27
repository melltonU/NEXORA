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
    const string SettingsKey = @"HKEY_CURRENT_USER\Software\PCOptimizer";

    static string InstallFolder() {
        string saved = Reg(SettingsKey, "ProgramsFolder");
        if (saved != null && Directory.Exists(saved)) return saved;
        string near = Path.Combine(Application.StartupPath, "2. PROGRAMS");
        return Directory.Exists(near) ? near : @"D:\new Windows\2. PROGRAMS";
    }

    void BuildInstall() {
        install = NewPage("Установка программ", "download");
        FillInstall();
    }

    void FillInstall() {
        foreach (var t in install.Tiles) if (t.Picture != null) t.Picture.Dispose();
        install.Tiles.Clear(); install.Actions.Clear();
        string folder = InstallFolder();
        Pill_(install, "Выбрать папку", true, () => {
            using (var dialog = new FolderBrowserDialog()) {
                dialog.Description = "Папка с установщиками";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                Registry.SetValue(SettingsKey, "ProgramsFolder", dialog.SelectedPath);
            }
            FillInstall(); ui.Animate();
        });
        Pill_(install, "Открыть папку", false, () => { if (Directory.Exists(folder)) Open(folder); });
        Pill_(install, "Обновить список", false, () => { FillInstall(); ui.Animate(); });
        try {
            if (!Directory.Exists(folder)) { Add(install, "Папка не найдена", "Нажми «Выбрать папку»: " + folder, 1); return; }
            var files = Directory.GetFiles(folder);
            Array.Sort(files, StringComparer.CurrentCultureIgnoreCase);
            foreach (var file in files) {
                var path = file;
                string ext = Path.GetExtension(path).ToLowerInvariant();
                if (ext == ".ini") continue;
                bool setup = ext == ".exe" || ext == ".msi" || ext == ".appinstaller" || ext == ".msix" || ext == ".msixbundle";
                string size = Safe(() => string.Format("{0:N1} МБ", new FileInfo(path).Length / 1048576.0));
                var c = Add(install, Path.GetFileNameWithoutExtension(path), (setup ? "Установщик, " : "Файл " + ext + ", ") + size, 2);
                try { using (var icon = Icon.ExtractAssociatedIcon(path)) if (icon != null) c.Picture = icon.ToBitmap(); }
                catch (Exception) { }
                c.ButtonText = setup ? "Установить" : "Открыть";
                c.Act = () => Open(path);
            }
        } catch (Exception ex) { Add(install, "Не удалось прочитать папку", ex.Message, 1); }
    }

    // через проводник файл запускается как по двойному клику, без лишних прав администратора
    void Open(string path) {
        try {
            Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"), "\"" + path + "\"");
            Status(G.Accent2, "Запускаю: " + Path.GetFileName(path));
            if (File.Exists(path)) Log("Запуск файла: " + Path.GetFileName(path));
        } catch (Exception ex) { Status(G.Warn, "Ошибка: " + ex.Message); }
    }
}
