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
    const string ApplyWarn = "Будут применены все системные твики, кроме отключения UAC. Геолокация тоже выключится.";
    const string CleanWarn = "Безвозвратно очистятся Корзина, временные файлы, кэш обновлений и ВСЕ журналы событий Windows.";

    void Launch(string file, string args) {
        try {
            var i = new ProcessStartInfo(file, args ?? "");
            i.UseShellExecute = true; i.WorkingDirectory = Environment.SystemDirectory; Process.Start(i);
        } catch (Exception ex) { Status(G.Warn, "Ошибка: " + ex.Message); }
    }

    void Button_(Page p, string title, string sub, string button, string warning, Action act) {
        var t = Add(p, title, sub, 1);
        t.ButtonText = button;
        t.Act = () => { if (Confirm(warning)) act(); };
    }

    void BuildStart() {
        var p = NewPage("Быстрый старт", "bolt");
        Action<string, string, string, string, string> link = (title, sub, target, args, warn) =>
            Button_(p, title, sub, "Открыть", warn, () => Launch(target, args));
        link("1. Точка восстановления", "Защита системы: кнопка «Создать»", Sys32("SystemPropertiesProtection.exe"), null, null);
        link("2. Установить обновления Windows", "Центр обновления Windows", "ms-settings:windowsupdate", null, null);
        link("3. Отключить Defender", "Открывает настройки защиты от вирусов", "windowsdefender://threatsettings", null,
            "Без защиты в реальном времени компьютер уязвим для вирусов. После своих дел включи её обратно.");
        link("4. Приостановить обновления Windows", "В центре обновления: «Приостановить»", "ms-settings:windowsupdate", null, null);
        link("5. Отключить ускорение мыши", "Снять галочку «повышенную точность»", Sys32("control.exe"), "main.cpl,,2", null);
    }

    void BuildSystem() {
        var p = NewPage("Оптимизация", "sliders");
        Pill_(p, "Применить всё", true, () => ApplyAllSafe("Применить всё"));
        ScriptPill(p, "Вернуть стандартные", false, Data.RestoreAll, null);
        ScriptPill(p, "Очистить панель задач", false, Data.Taskbar, "Все закреплённые значки на панели задач будут откреплены.");
        var pw = Add(p, "Схема питания", "...", 2);
        pw.ButtonText = "Сменить";
        pw.Help = Help.Power;
        pw.Read = t => t.Sub = !ready ? "..." :
            "Сейчас: " + (power == "1" ? "высокая производительность" : power == "2" ? "максимальная" : "сбалансированная / другая");
        pw.Act = () => Run(power == "0" ? Data.PowerHigh : power == "1" ? Data.PowerUlt : Data.PowerBal, "Смена схемы питания...");
        string[][] names = {
            new[]{"Отключить фоновые приложения", "UWP-приложения не работают в фоне"},
            new[]{"Отключить оптимизацию доставки", "Служба раздачи и загрузки обновлений"},
            new[]{"Отключить ускоренный запуск Edge", "Edge не висит в фоне после закрытия"},
            new[]{"Отключить гибернацию", "Освобождает место на системном диске"},
            new[]{"Отключить быстрый запуск", "Полное выключение компьютера"},
            new[]{"Отключить телеметрию и рекламу", "Заодно выключает геолокацию"},
            new[]{"Отключить Copilot", "ИИ-помощник Windows"},
            new[]{"Отключить запросы UAC", "Не рекомендуется: ослабляет защиту"},
            new[]{"Быстрые меню", "Задержка 20 мс вместо 400"},
            new[]{"Обои без сжатия", "Максимальное качество JPEG"},
            new[]{"Скрыть «Рекомендуем»", "Раздел в меню «Пуск»"},
            new[]{"Отключить ускорение мыши", "Курсор движется равномерно"},
            new[]{"Отключить залипание клавиш", "Без окна после нескольких нажатий Shift"} };
        var fx = Add(p, "Отключить анимации и прозрачность", "", 2);
        fx.HasToggle = true;
        fx.Help = Help.Effects;
        fx.Read = t => { t.On = EffectsOff(); Mark(t, t.On, "Применено", "Не применено", "Меньше визуальных эффектов"); };
        fx.Act = () => SetEffects(EffectsOff());
        for (int n = 0; n < Data.Sys.Length; n++) {
            int i = n; var d = Data.Sys[i];
            var c = Add(p, names[i][0], names[i][1], 2);
            c.HasToggle = true;
            c.Help = Help.Sys[i]; c.Art = Help.SysArt[i];
            c.Read = t => { t.On = !SysOn(i); Mark(t, t.On, "Применено", "Не применено", names[i][1]); };
            c.Act = () => {
                bool on = SysOn(i);
                string warn = null;
                if (i == 7 && on) warn = "Программы смогут получать права администратора без вопроса. Это заметно ослабляет защиту ПК.";
                if (Confirm(warn)) Run(on ? d[2] : d[3], names[i][0] + (on ? ": включаю" : ": отменяю") + "...");
            };
        }
    }
}
