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
// Сведения о железе
partial class MainForm {
    Page hardware;
    bool hardwareLoaded, hardwareLoading;
    readonly List<string[]> specs = new List<string[]>();

    // каждая строка вывода: название|значение
    const string HardwareScript =
        "Get-CimInstance Win32_Processor | ForEach-Object { 'Процессор|' + $_.Name.Trim() + ', ядер: ' + $_.NumberOfCores + ', потоков: ' + $_.NumberOfLogicalProcessors }; " +
        "Get-CimInstance Win32_BaseBoard | ForEach-Object { 'Материнская плата|' + $_.Manufacturer + ' ' + $_.Product }; " +
        "Get-CimInstance Win32_BIOS | ForEach-Object { 'BIOS|' + $_.SMBIOSBIOSVersion + ' от ' + $_.ReleaseDate.ToString('dd.MM.yyyy') }; " +
        "Get-CimInstance Win32_PhysicalMemory | ForEach-Object { 'Память|' + [math]::Round($_.Capacity / 1GB) + ' ГБ, ' + $_.ConfiguredClockSpeed + ' МГц, ' + $_.Manufacturer + ' ' + $_.PartNumber }; " +
        "Get-CimInstance Win32_VideoController | ForEach-Object { 'Видеокарта|' + $_.Name + ', драйвер ' + $_.DriverVersion }; " +
        "Get-CimInstance Win32_VideoController | Where-Object { $_.CurrentHorizontalResolution } | ForEach-Object { 'Экран|' + $_.CurrentHorizontalResolution + ' x ' + $_.CurrentVerticalResolution + ', ' + $_.CurrentRefreshRate + ' Гц' }; " +
        "Get-CimInstance Win32_DiskDrive | ForEach-Object { 'Накопитель|' + $_.Model + ', ' + [math]::Round($_.Size / 1000000000) + ' ГБ' }";

    void BuildHardware() {
        hardware = NewPage("Железо", "chip");
        FillHardware();
        ui.Opened += page => { if (page == hardware && !hardwareLoaded) LoadHardware(); };
    }

    void FillHardware() {
        hardware.Tiles.Clear(); hardware.Actions.Clear();
        Pill_(hardware, "Скопировать всё", true, () => {
            if (specs.Count == 0) { Status(G.Warn, "Данные ещё не получены."); return; }
            try {
                Clipboard.SetText(string.Join(Environment.NewLine, specs.Select(p => p[0] + ": " + p[1]).ToArray()));
                Status(G.Accent2, "Скопировано. Вставь в чат через Ctrl+V.");
            } catch (Exception ex) { Status(G.Warn, "Ошибка: " + ex.Message); }
        });
        Pill_(hardware, "Обновить", false, LoadHardware);
        foreach (var p in specs) Add(hardware, p[0], p[1], 1);
        if (specs.Count == 0) Add(hardware, "Сведения о компьютере", hardwareLoading ? "Читаю..." : "Нажми «Обновить»", 1);
    }

    async void LoadHardware() {
        if (hardwareLoading) return;
        hardwareLoading = true; FillHardware(); ui.Animate();
        string text = "";
        try {
            // UTF-8, чтобы русские подписи не превратились в вопросы
            text = await Task.Run(() => {
                var p = Hidden(Sys32(@"WindowsPowerShell\v1.0\powershell.exe"),
                    "-NoProfile -Command \"[Console]::OutputEncoding = [Text.Encoding]::UTF8; " + HardwareScript + "\"");
                p.RedirectStandardOutput = true; p.StandardOutputEncoding = Encoding.UTF8;
                using (var proc = Process.Start(p)) { string s = proc.StandardOutput.ReadToEnd(); proc.WaitForExit(); return s; }
            });
        } catch (Exception ex) { Status(G.Warn, "Ошибка: " + ex.Message); }
        specs.Clear();
        foreach (var line in text.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)) {
            var p = line.Trim().Split(new[] { '|' }, 2);
            if (p.Length == 2) specs.Add(p);
        }
        hardwareLoaded = specs.Count > 0; hardwareLoading = false;
        FillHardware(); ui.Animate();
    }
}
