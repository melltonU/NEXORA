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

// Подсказки к функциям: тексты и схемы «до и после»
static class Help {
    public static readonly string Power = "Переключает схему электропитания по кругу: сбалансированная, высокая, максимальная. " +
        "На высокой и максимальной процессор реже снижает частоту. Ноутбук быстрее разряжается и сильнее греется.";
    public static readonly string Effects = "Ставит «Особые эффекты» в параметрах быстродействия: остаются только эскизы, " +
        "прозрачное выделение, содержимое окна при перетаскивании и сглаживание шрифтов. Остальные галочки снимаются, прозрачность тоже выключается.";

    // в порядке Data.Sys
    public static readonly string[] Sys = {
        "Приложения из Microsoft Store перестают работать в фоне. Меньше расход памяти, но уведомления от них могут не приходить.",
        "Windows перестаёт обмениваться частями обновлений с другими компьютерами. Сами обновления по-прежнему скачиваются с серверов Microsoft.",
        "Edge не загружается заранее и не остаётся в фоне после закрытия. Первый запуск браузера может стать чуть медленнее.",
        "Отключает режим гибернации и удаляет файл hiberfil.sys, это освобождает несколько гигабайт. Быстрый запуск тоже перестанет работать.",
        "«Завершение работы» будет полностью выключать компьютер. Помогает, если после обновлений или с драйверами бывают странности. Включение может стать чуть дольше.",
        "Отключает службу диагностики, рекламные подсказки, рекламный идентификатор, отчёты об ошибках и доступ к геолокации. Карты и погода не смогут определять, где ты.",
        "Запрещает помощника Copilot с помощью политики Windows. Само приложение при этом не удаляется.",
        "Windows перестанет спрашивать подтверждение, когда программа просит права администратора. Вирус тоже получит их молча. Лучше не отключать.",
        "Подменю раскрываются почти сразу при наведении: задержка 20 мс вместо 400.",
        "Windows перестаёт сильно сжимать картинку, поставленную на рабочий стол. Подействует после повторной установки обоев.",
        "Убирает блок «Рекомендуем» из меню «Пуск». На некоторых редакциях Windows 11 может не сработать.",
        "Курсор смещается ровно настолько, насколько двигается мышь, независимо от скорости руки. Удобно в шутерах.",
        "Пятикратное нажатие Shift и подобные сочетания больше не открывают окно специальных возможностей посреди игры."
    };
    public static readonly string[] SysArt = { null, null, null, null, null, null, null, "uac", "menu", null, "start", "mouse", "sticky" };

    // в порядке Data.Exp
    public static readonly string[] Exp = {
        "Проводник открывается сразу на списке дисков «Этот компьютер», а не на странице «Главная».",
        "Убирает пункт «Главная» из боковой панели проводника. Файлы никуда не пропадают.",
        "Убирает пункт «Галерея» из боковой панели. Фотографии остаются на месте.",
        "Убирает пункт «Сеть» из боковой панели. Сама сеть и интернет работают как раньше.",
        "Добавляет корзину в боковую панель проводника.",
        "Прячет значок корзины с рабочего стола. Удалённые файлы по-прежнему попадают в корзину.",
        "Уменьшает отступы между строками: на экран помещается больше файлов.",
        "Проводник не показывает недавние и частые файлы и папки.",
        "По правой кнопке мыши сразу открывается полное меню, как в Windows 10, без «Показать дополнительные параметры»."
    };
    public static readonly string[] ExpArt = { "thispc", "nav:Главная", "nav:Галерея", "nav:Сеть", "bin", "desk", "compact", "recent", "context" };

    public static void Draw(Graphics g, string art, RectangleF r) {
        float gap = G.S(10), w = (r.Width - gap) / 2;
        for (int side = 0; side < 2; side++) {
            var box = new RectangleF(r.X + side * (w + gap), r.Y, w, r.Height);
            G.Fill(g, box, G.S(8), G.Back);
            G.Border(g, box, G.S(8), side == 1 ? G.Accent : G.Line);
            G.Write(g, side == 0 ? "До" : "После", G.Small, new RectangleF(box.X + G.S(8), box.Y + G.S(3), w, G.S(18)),
                side == 1 ? G.Accent2 : G.Muted, false);
            var inner = new RectangleF(box.X + G.S(8), box.Y + G.S(24), w - G.S(16), box.Height - G.S(30));
            Scene(g, art, inner, side == 1);
        }
    }

    // строки списка; marked подсвечивается
    static void Rows(Graphics g, RectangleF r, string[] rows, float step, string marked) {
        for (int i = 0; i < rows.Length; i++) {
            var line = new RectangleF(r.X, r.Y + i * step, r.Width, step);
            if (rows[i] == marked) G.Fill(g, line, G.S(4), G.A(70, G.Accent));
            G.Write(g, rows[i], G.Small, line, G.Text, false);
        }
    }

    static void Scene(Graphics g, string art, RectangleF r, bool after) {
        float step = G.S(17);
        if (art.StartsWith("nav:")) {
            string item = art.Substring(4);
            var all = new List<string> { "Главная", "Галерея", "Рабочий стол", "Сеть" };
            if (after) all.Remove(item);
            Rows(g, r, all.ToArray(), step, after ? null : item);
        } else if (art == "bin") {
            Rows(g, r, after ? new[] { "Рабочий стол", "Загрузки", "Корзина" } : new[] { "Рабочий стол", "Загрузки" }, step, "Корзина");
        } else if (art == "thispc") {
            Rows(g, r, after ? new[] { "Этот компьютер", "Диск C:", "Диск D:" } : new[] { "Главная", "Недавние файлы", "Избранное" },
                step, after ? "Этот компьютер" : "Главная");
        } else if (art == "recent") {
            Rows(g, r, after ? new[] { "Недавние файлы", "(пусто)" } : new[] { "Недавние файлы", "отчёт.docx", "фото.png" }, step, null);
        } else if (art == "compact") {
            var files = new[] { "Файл 1", "Файл 2", "Файл 3", "Файл 4", "Файл 5" };
            if (!after) files = new[] { "Файл 1", "Файл 2", "Файл 3" };
            Rows(g, r, files, after ? G.S(14) : G.S(24), null);
        } else if (art == "context") {
            Rows(g, r, after ? new[] { "Открыть", "Открыть с помощью", "Отправить", "Свойства" }
                : new[] { "Открыть", "Свойства", "Доп. параметры >" }, step, after ? null : "Доп. параметры >");
        } else if (art == "desk") {
            G.Fill(g, r, G.S(4), G.A(50, G.Accent));
            if (!after) {
                Icons.Draw(g, "trash", new RectangleF(r.X + G.S(8), r.Y + G.S(8), G.S(22), G.S(22)), G.Text);
                G.Write(g, "Корзина", G.Small, new RectangleF(r.X + G.S(2), r.Y + G.S(32), r.Width, G.S(18)), G.Text, false);
            }
        } else if (art == "start") {
            Rows(g, r, after ? new[] { "Закреплённые", "[ ] [ ] [ ] [ ]", "[ ] [ ] [ ] [ ]" }
                : new[] { "Закреплённые", "[ ] [ ] [ ] [ ]", "Рекомендуем", "файл, файл..." }, step, after ? null : "Рекомендуем");
        } else if (art == "menu") {
            Rows(g, r, new[] { "Создать  >", after ? "Подменю: сразу" : "Подменю: ждём 0,4 с" }, G.S(22), after ? "Подменю: сразу" : null);
        } else if (art == "uac") {
            Rows(g, r, after ? new[] { "Программа получает", "права без вопроса" } : new[] { "Окно Windows:", "«Разрешить?»", "Да       Нет" }, step, null);
        } else if (art == "sticky") {
            Rows(g, r, after ? new[] { "Shift x5", "Ничего не происходит" } : new[] { "Shift x5", "Всплывает окно", "«Залипание клавиш»" }, step, null);
        } else if (art == "mouse") {
            // связь скорости мыши и смещения курсора
            var pts = new PointF[21];
            for (int i = 0; i < pts.Length; i++) {
                float x = i / 20f, y = after ? x * 0.8f : x * x;
                pts[i] = new PointF(r.X + x * r.Width, r.Bottom - G.S(16) - y * (r.Height - G.S(20)));
            }
            using (var pen = new Pen(after ? G.Accent2 : G.Muted, G.S(2))) g.DrawLines(pen, pts);
            G.Write(g, "скорость руки", G.Small, new RectangleF(r.X, r.Bottom - G.S(15), r.Width, G.S(16)), G.Muted, true);
        }
    }
}
