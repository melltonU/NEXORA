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
    void FillJournal() {
        journalPage.Tiles.Clear(); journalPage.Actions.Clear();
        Pill_(journalPage, "Открыть файл", true, () => {
            if (File.Exists(Journal.File_)) Launch(Sys32("notepad.exe"), "\"" + Journal.File_ + "\"");
            else Status(G.Warn, "Журнал пока пуст.");
        });
        Pill_(journalPage, "Очистить журнал", false, () => {
            if (!Confirm("Все записи журнала будут удалены.")) return;
            try { File.Delete(Journal.File_); }
            catch (Exception ex) { Status(G.Warn, "Ошибка: " + ex.Message); }
            FillJournal(); ui.Animate();
        });
        try {
            foreach (var e in Journal.Last(100))
                Add(journalPage, e.Action, e.Time + "  ·  " + e.Result, 1).Dot = e.Result == "Выполнено" ? G.Accent2 : G.Warn;
            if (journalPage.Tiles.Count == 0) Add(journalPage, "Пока пусто", "Здесь появится всё, что ты сделаешь в программе", 1);
        } catch (Exception ex) { Add(journalPage, "Не удалось прочитать журнал", ex.Message, 1); }
    }

    void Log(string action) {
        Journal.Add(action, null);
        FillJournal(); ui.Animate();
    }
}
