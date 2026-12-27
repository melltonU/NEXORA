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

partial class MainForm : Form {
    Canvas ui = new Canvas();
    Page home, install, startupPage, journalPage;
    string power = "0", installed = "", gpu = "";
    bool ready;

    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int value, int size);

    [STAThread]
    static void Main(string[] args) {
        try { SetProcessDPIAware(); } catch (EntryPointNotFoundException) { }
        Application.EnableVisualStyles();
        bool admin = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
        if (!admin && !(args.Length > 0 && args[0] == "--test")) {
            try {
                var p = new ProcessStartInfo(Application.ExecutablePath);
                p.Verb = "runas"; p.UseShellExecute = true; Process.Start(p);
            } catch { MessageBox.Show("Нужны права администратора.", "NEXORA"); }
            return;
        }
        bool first;
        using (new System.Threading.Mutex(true, @"Local\NEXORA_single", out first)) {
            if (!first) { MessageBox.Show("NEXORA уже запущена.", "NEXORA"); return; }
            Application.Run(new MainForm());
        }
    }

    MainForm() {
        using (var g = CreateGraphics()) G.K = g.DpiX / 96f;
        Text = "NEXORA"; BackColor = G.Back;
        try {
            var icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (icon != null) Icon = icon;
        } catch (Exception) { }
        using (var stream = typeof(MainForm).Assembly.GetManifestResourceStream("logo.png"))
            if (stream != null) ui.Logo = new Bitmap(stream);
        var screen = Screen.PrimaryScreen.WorkingArea;
        ClientSize = new Size(Math.Min(G.S(1280), screen.Width - 30), Math.Min(G.S(820), screen.Height - 60));
        MinimumSize = new Size(Math.Min(G.S(960), screen.Width), Math.Min(G.S(600), screen.Height));
        StartPosition = FormStartPosition.CenterScreen;
        ui.Dock = DockStyle.Fill; Controls.Add(ui);

        home = NewPage("Главная", "home");
        BuildStart(); BuildSystem(); BuildInstall(); BuildApps(); BuildExplorer(); BuildRepair();
        BuildFiles(); BuildHardware();
        startupPage = NewPage("Автозагрузка", "power");
        journalPage = NewPage("Журнал", "journal");
        FillHome(); FillStartup(); FillJournal(); FillDisks(); ReadAll();
        Shown += (s, e) => StartMonitor();
        Shown += (s, e) => Run(null, "Проверяю состояние...");
    }

    protected override void OnHandleCreated(EventArgs e) {
        base.OnHandleCreated(e);
        ApplyCaption();
    }

    // тёмный заголовок окна в цвет фона
    void ApplyCaption() {
        try {
            int dark = 1; DwmSetWindowAttribute(Handle, 20, ref dark, 4);
            // цвета заголовка задаются в формате BGR
            int caption = 0x00190D08; DwmSetWindowAttribute(Handle, 35, ref caption, 4);
            int ink = 0x00FCF6F2; DwmSetWindowAttribute(Handle, 36, ref ink, 4);
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
    }

    static string HintFor(string page) {
        switch (page) {
            case "Главная": return "Состояние компьютера и быстрые действия";
            case "Быстрый старт": return "Первые шаги после установки Windows";
            case "Оптимизация": return "Системные настройки: переключатель включён, значит твик применён";
            case "Установка программ": return "Установщики из твоей папки";
            case "Удаление программ": return "Встроенные приложения Windows, которые можно убрать";
            case "Проводник": return "Внешний вид и поведение проводника";
            case "Ремонт": return "Проверка и восстановление системы";
            case "Автозагрузка": return "Что запускается вместе с Windows";
            case "Журнал": return "Что и когда менялось";
            case "Файлы": return "Поиск по всем дискам и что занимает место";
            case "Железо": return "Из чего собран компьютер";
            default: return "";
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e) {
        if (ui.Busy && e.CloseReason == CloseReason.UserClosing &&
            !Confirm("Команды ещё выполняются. Если закрыть сейчас, изменения могут примениться не полностью."))
            e.Cancel = true;
        base.OnFormClosing(e);
    }

    Page NewPage(string name, string icon) {
        var p = new Page { Name = name, Icon = icon, Hint = HintFor(name) };
        ui.Pages.Add(p); return p;
    }

    Tile Add(Page page, string title, string sub, int columns) {
        var t = new Tile { Title = title, Sub = sub, Columns = columns };
        page.Tiles.Add(t); return t;
    }

    void Pill_(Page page, string text, bool primary, Action act) {
        page.Actions.Add(new Pill { Text = text, Primary = primary, Act = act });
    }

    void ScriptPill(Page page, string text, bool primary, string script, string warning) {
        Pill_(page, text, primary, () => { if (Confirm(warning)) Run(script, text + "..."); });
    }

    void Status(Color color, string text) { ui.StatusColor = color; ui.Status = text; ui.Invalidate(); }

    bool Confirm(string warning) {
        return warning == null || MessageBox.Show(this, warning + "\n\nПродолжить?", "Внимание",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    // индикатор состояния и подпись карточки с переключателем
    static void Mark(Tile t, bool on, string yes, string no, string detail) {
        t.Dot = on ? G.Accent2 : G.Muted;
        t.Sub = (on ? yes : no) + (detail == null ? "" : "  ·  " + detail);
    }

    void ReadAll() {
        foreach (var page in ui.Pages)
            foreach (var t in page.Tiles)
                if (t.Read != null) try { t.Read(t); } catch (Exception) { t.Sub = "?"; }
        ui.Animate();
    }
}
