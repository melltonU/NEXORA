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
    // ---------- точка восстановления перед «Применить всё» ----------

    // Windows создаёт не больше одной точки в сутки, поэтому ограничение снимается на время вызова
    const string RestorePointScript =
        "$k = 'HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\SystemRestore'; $n = 'SystemRestorePointCreationFrequency'; " +
        "$old = (Get-ItemProperty -Path $k -Name $n -ErrorAction SilentlyContinue).$n; " +
        "try { Set-ItemProperty -Path $k -Name $n -Value 0 -Type DWord -ErrorAction Stop; " +
        "Checkpoint-Computer -Description 'NEXORA' -RestorePointType MODIFY_SETTINGS -ErrorAction Stop -WarningAction Stop; 'OK' } " +
        "catch { 'FAIL' } " +
        "finally { if ($old -eq $null) { Remove-ItemProperty -Path $k -Name $n -ErrorAction SilentlyContinue } " +
        "else { Set-ItemProperty -Path $k -Name $n -Value $old -Type DWord } }";

    async void ApplyAllSafe(string title) {
        if (ui.Busy || !Confirm(ApplyWarn)) return;
        ui.Busy = true; Status(G.Warn, "Создаю точку восстановления, это может занять пару минут..."); ui.Animate();
        bool created = false;
        try { created = await Task.Run(() => PowerShell(RestorePointScript).EndsWith("OK")); }
        catch (Exception) { }
        ui.Busy = false;
        Journal.Add("Точка восстановления", created ? null : new List<string> { "Checkpoint-Computer" });
        if (!created && !Confirm("Точку восстановления создать не удалось. Обычно это значит, что защита системы выключена: " +
                "её можно включить в разделе «Быстрый старт».\nМожно применить твики и без точки.")) {
            Status(G.Warn, "Отменено: точка восстановления не создана.");
            FillJournal(); ui.Animate();
            return;
        }
        Run(Data.ApplyAll, title + "...");
    }

    // ---------- анимации и прозрачность ----------

    [StructLayout(LayoutKind.Sequential)]
    struct AnimationInfo { public uint Size; public int MinAnimate; }
    [DllImport("user32.dll", EntryPoint = "SystemParametersInfo")] static extern bool SpiSet(uint action, uint param, IntPtr value, uint flags);
    [DllImport("user32.dll", EntryPoint = "SystemParametersInfo")] static extern bool SpiGet(uint action, uint param, out int value, uint flags);
    [DllImport("user32.dll", EntryPoint = "SystemParametersInfo")] static extern bool SpiAnimation(uint action, uint param, ref AnimationInfo info, uint flags);

    const string Personalize = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    static bool EffectsOff() {
        int animation;
        return Reg(Personalize, "EnableTransparency") == "0" && SpiGet(0x1042, 0, out animation, 0) && animation == 0;
    }

    // Выключенные эффекты = набор галочек «Особые эффекты» в «Параметрах быстродействия»:
    // остаются только эскизы, прозрачный прямоугольник выделения, содержимое окна при перетаскивании и сглаживание шрифтов.
    // enabled = true возвращает стандартный вид Windows.
    void SetEffects(bool enabled) {
        var failed = new List<string>();
        const string CV = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\";
        const string DWM = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\DWM";
        try {
            int v = enabled ? 1 : 0;
            Action<string, string, int> set = (key, name, value) => Registry.SetValue(key, name, value, RegistryValueKind.DWord);
            set(CV + "VisualEffects", "VisualFXSetting", enabled ? 0 : 3);
            set(Personalize, "EnableTransparency", v);
            set(CV + "Advanced", "TaskbarAnimations", v);       // анимация на панели задач
            set(CV + "Advanced", "ListviewShadow", v);          // тени значков на рабочем столе
            set(CV + "Advanced", "IconsOnly", 0);               // эскизы вместо значков: всегда включено
            set(CV + "Advanced", "ListviewAlphaSelect", 1);     // прозрачный прямоугольник выделения: всегда включено
            set(DWM, "EnableAeroPeek", v);                      // Peek
            set(DWM, "AlwaysHibernateThumbnails", 0);           // сохранение эскизов панели задач

            // 3 = сохранить и сообщить открытым окнам
            var info = new AnimationInfo { Size = 8, MinAnimate = v };
            if (!SpiAnimation(0x0049, 8, ref info, 3)) failed.Add("анимация сворачивания окон");
            uint[] effects = { 0x1043, 0x1007, 0x1015, 0x1025, 0x101B, 0x1005, 0x1003, 0x1017 };
            string[] names = { "анимация элементов окон", "гладкое прокручивание списков", "затухание меню после вызова команды",
                "тени окон", "тень под указателем мыши", "скольжение при раскрытии списков", "эффекты меню", "эффекты подсказок" };
            for (int i = 0; i < effects.Length; i++)
                if (!SpiSet(effects[i], 0, (IntPtr)v, 3)) failed.Add(names[i]);
            if (!SpiSet(0x0025, 1, IntPtr.Zero, 3)) failed.Add("содержимое окна при перетаскивании");
            if (!SpiSet(0x004B, 1, IntPtr.Zero, 3)) failed.Add("сглаживание шрифтов");
        } catch (Exception ex) { failed.Add(ex.Message); }
        Journal.Add(enabled ? "Анимации и прозрачность: включаю" : "Анимации и прозрачность: отключаю", failed);
        if (failed.Count > 0) Status(G.Warn, "Не всё получилось изменить. Подробности в разделе «Журнал».");
        else Status(G.Accent2, "Готово. Чтобы все галочки обновились, выйди из Windows и зайди снова.");
        ReadAll(); FillJournal(); ui.Animate();
    }

    // ---------- здоровье дисков ----------

    const string DiskScript = "Get-PhysicalDisk | ForEach-Object { $r = $_ | Get-StorageReliabilityCounter -ErrorAction SilentlyContinue; " +
        "$_.FriendlyName + '|' + $_.MediaType + '|' + $_.HealthStatus + '|' + $_.Size + '|' + $r.Temperature + '|' + $r.Wear }";

    Page repairPage;
    string disks = "";
    readonly List<Tile> diskTiles = new List<Tile>();

    void FillDisks() {
        foreach (var old in diskTiles) repairPage.Tiles.Remove(old);
        diskTiles.Clear();
        foreach (var line in disks.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)) {
            var p = line.Trim().Split(new[] { '|' });
            if (p.Length < 6) continue;
            string state = p[2] == "Healthy" ? "исправен" : p[2] == "Warning" ? "есть предупреждения, сделай копию важных файлов"
                : p[2] == "Unhealthy" ? "неисправен, срочно сохрани важные файлы" : "состояние неизвестно";
            string text = "Состояние: " + state;
            long size; if (long.TryParse(p[3], out size)) text += "  ·  " + (size / 1000000000) + " ГБ";
            if (p[1] == "SSD" || p[1] == "HDD") text += "  ·  " + p[1];
            int n; if (int.TryParse(p[4], out n) && n > 0) text += "  ·  " + n + " °C";
            if (p[1] == "SSD" && int.TryParse(p[5], out n)) text += "  ·  износ " + n + "%";
            var tile = Add(repairPage, "Диск: " + p[0], text, 1);
            tile.Dot = p[2] == "Healthy" ? G.Accent2 : G.Warn;
            diskTiles.Add(tile);
        }
        if (diskTiles.Count == 0) diskTiles.Add(Add(repairPage, "Здоровье дисков",
            ready ? "Windows не вернула данные о дисках" : "Проверяю...", 1));
    }
}
