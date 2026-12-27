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
    void BuildApps() {
        var p = NewPage("Удаление программ", "trash");
        ScriptPill(p, "Удалить всё", true, Data.RemoveAll,
            "Удалятся все программы из списка, включая Камеру, Записки и Outlook. Edge, Teams и Outlook будут принудительно закрыты, сохрани свою работу.");
        string[] names = { "Камера", "Dev Home", "Центр отзывов", "Microsoft 365 Copilot", "Поиск Bing в «Пуске»",
            "Clipchamp", "Новости", "Teams", "Microsoft To Do", "Outlook (новый)",
            "Power Automate", "Быстрая помощь", "Пасьянсы", "Запись звука", "Записки" };
        for (int n = 0; n < Data.Apps.Length; n++) {
            var d = Data.Apps[n]; var name = names[n];
            Func<bool> present = () => {
                if (d[1] == "@bing")
                    return Reg(@"HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions") == null;
                foreach (var part in d[1].Split(new[] { '|' }))
                    if (installed.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0) return true;
                return false;
            };
            var c = Add(p, name, "...", 2);
            c.Read = t => {
                bool there = ready && present();
                t.Sub = !ready ? "..." : there ? "Установлено" : "Удалено";
                t.Dot = !ready ? Color.Empty : there ? G.Accent2 : G.Muted;
                t.ButtonText = there ? "Удалить" : null;
            };
            c.Act = () => {
                string warn = "Удалить: " + name + "?";
                if (d[1].StartsWith("Copilot")) warn += "\nБраузер Edge будет принудительно закрыт.";
                if (Confirm(warn)) Run(d[2], "Удаляю " + name + "...");
            };
        }
    }

    void BuildExplorer() {
        var p = NewPage("Проводник", "folder");
        ScriptPill(p, "Применить всё", true, Data.ExpAll, null);
        ScriptPill(p, "Вернуть стандартные", false, Data.ExpDef, null);
        ScriptPill(p, "Перезапустить проводник", false, Data.Restart, null);
        string[] names = { "Открывать «Этот компьютер»", "Скрыть «Главную»", "Скрыть «Галерею»", "Скрыть «Сеть»",
            "Корзина в боковой панели", "Убрать корзину с рабочего стола", "Компактный вид",
            "Не показывать недавние файлы", "Классическое контекстное меню" };
        bool[] onWhen = { true, false, false, false, true, true, true, false, true };
        for (int n = 0; n < Data.Exp.Length; n++) {
            int i = n; var d = Data.Exp[i];
            var c = Add(p, names[i], "Проводник Windows", 2);
            c.HasToggle = true;
            c.Read = t => { t.On = ExpOn(d[1]) == onWhen[i]; Mark(t, t.On, "Включено", "Выключено", null); };
            c.Act = () => Run(ExpOn(d[1]) ? d[4] : d[5], "Проводник: " + names[i] + (c.On ? ", отменяю" : ", включаю") + "...");
        }
    }

    void BuildRepair() {
        var p = NewPage("Ремонт", "wrench");
        Action<string, string, string, string> tool = (title, sub, command, warn) =>
            Button_(p, title, sub, "Запустить", warn, () =>
                Launch(Path.Combine(Environment.SystemDirectory, "cmd.exe"), "/k " + command));
        tool("Проверка системных файлов", "SFC: ищет и чинит повреждённые файлы", "sfc /scannow", null);
        tool("Восстановление образа Windows", "DISM: может идти 5–20 минут", "DISM /Online /Cleanup-Image /RestoreHealth", null);
        tool("Очистить кэш DNS", "Если не открываются сайты", "ipconfig /flushdns", null);
        tool("Сброс сети", "Winsock и TCP/IP, нужна перезагрузка", "\"netsh winsock reset & netsh int ip reset & ipconfig /flushdns\"",
            "Сетевые настройки сбросятся: вручную заданный IP и настройки VPN могут пропасть. После сброса нужна перезагрузка.");
    }

    void FillStartup() {
        startupPage.Tiles.Clear();
        try {
            foreach (var item in Startup.All()) {
                var a = item;
                var c = Add(startupPage, a.Name, "", 1);
                c.HasToggle = true;
                c.Read = t => { t.On = a.Enabled; Mark(t, t.On, "Запускается вместе с Windows", "Автозапуск выключен", null); };
                c.Act = () => {
                    try {
                        bool enable = !a.Enabled; a.Set(enable);
                        Status(G.Accent2, "Изменение сработает при следующем входе в Windows.");
                        Log("Автозагрузка: " + a.Name + (enable ? " включена" : " выключена"));
                    }
                    catch (Exception ex) { Status(G.Warn, "Ошибка: " + ex.Message); }
                    c.Read(c); ui.Animate();
                };
            }
            if (startupPage.Tiles.Count == 0) Add(startupPage, "Программ в автозагрузке не найдено", "", 1);
        } catch (Exception ex) { Add(startupPage, "Не удалось прочитать список", ex.Message, 1); }
    }
}
