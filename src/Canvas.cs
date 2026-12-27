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

class Canvas : Control {
    public readonly List<Page> Pages = new List<Page>();
    public int Current;
    public string Status = "";
    public Color StatusColor = G.Muted;
    public bool Busy;
    Bitmap back;
    readonly Timer timer = new Timer { Interval = 15 };
    float navY = -1, scroll, target, fade = 1f, spin;
    int contentHeight, grab = -1;
    object hover, pressed;
    Rectangle view, bar;
    Rectangle[] nav = new Rectangle[0];

    public readonly TextBox SearchBox = new TextBox();
    Rectangle searchArea;

    void PlaceSearch(bool show) {
        if (!show) { if (SearchBox.Visible) SearchBox.Visible = false; return; }
        var inner = new Rectangle(searchArea.X + G.S(44), searchArea.Y + (searchArea.Height - SearchBox.PreferredHeight) / 2,
            searchArea.Width - G.S(58), SearchBox.PreferredHeight);
        if (SearchBox.Bounds != inner) SearchBox.Bounds = inner;
        if (!SearchBox.Visible) SearchBox.Visible = true;
    }

    public Canvas() {
        SearchBox.BorderStyle = BorderStyle.None; SearchBox.BackColor = G.Card; SearchBox.ForeColor = G.Text;
        SearchBox.Font = G.Bold; SearchBox.Visible = false;
        SearchBox.MouseWheel += (s, e) => OnMouseWheel(e);
        Controls.Add(SearchBox);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        timer.Tick += (s, e) => Step();
    }

    public void Animate() { timer.Start(); Invalidate(); }

    public event Action<Page> Opened;

    public void Open(int index) {
        if (index == Current) return;
        Current = index; scroll = target = 0; fade = 0; hover = pressed = null;
        Animate();
        if (Opened != null) Opened(Pages[index]);
    }

    static bool Near(ref float value, float goal, float speed) {
        value += (goal - value) * speed;
        if (Math.Abs(goal - value) > 0.004f) return false;
        value = goal; return true;
    }

    // подсветка при наведении плавно нарастает и гаснет
    bool Fade(ref float glow, object id) { return Near(ref glow, hover == id && !Busy ? 1f : 0f, 0.22f); }

    void Step() {
        bool done = true;
        if (nav.Length > Current) done &= Near(ref navY, nav[Current].Y, 0.24f);
        done &= Near(ref scroll, target, 0.3f);
        done &= Near(ref fade, 1f, 0.16f);
        foreach (var p in Pages) done &= Fade(ref p.Glow, p);
        foreach (var p in Pages[Current].Actions) done &= Fade(ref p.Glow, p);
        foreach (var t in Pages[Current].Tiles) {
            done &= Fade(ref t.Glow, t);
            if (t.HasToggle) done &= Near(ref t.Knob, t.On && t.Ready ? 1f : 0f, 0.26f);
        }
        if (Busy) { spin = (spin + 7) % 360; done = false; }
        if (done) timer.Stop();
        Invalidate();
    }

    // спокойный тёмный фон с едва заметным голубым свечением
    void MakeBack() {
        if (back != null) back.Dispose();
        back = new Bitmap(Math.Max(1, Width), Math.Max(1, Height), System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        using (var g = Graphics.FromImage(back)) {
            g.Clear(G.Back);
            Glow(g, 0.85f, -0.05f, 0.45f, G.A(30, G.Accent));
            Glow(g, 0.30f, 1.10f, 0.40f, G.A(14, G.Accent2));
        }
    }

    void Glow(Graphics g, float x, float y, float radius, Color c) {
        float r = Math.Max(Width, Height) * radius;
        using (var p = new GraphicsPath()) {
            p.AddEllipse(x * Width - r, y * Height - r, r * 2, r * 2);
            using (var b = new PathGradientBrush(p)) {
                b.CenterColor = c; b.SurroundColors = new[] { Color.FromArgb(0, c) };
                g.FillPath(b, p);
            }
        }
    }

    const int SideWidth = 244;

    void Arrange() {
        var page = Pages[Current];
        int side = G.S(SideWidth), pad = G.S(28);
        view = new Rectangle(side + pad - G.S(6), G.S(100), Width - side - pad * 2 + G.S(18), Math.Max(10, Height - G.S(100) - G.S(66)));
        if (page.Search) {
            searchArea = new Rectangle(view.X + G.S(6), view.Y + G.S(4), view.Width - G.S(20), G.S(40));
            view.Y += G.S(54); view.Height = Math.Max(10, view.Height - G.S(54));
        }
        int gap = G.S(14), width = view.Width - G.S(20), x = 0, y = G.S(6);
        foreach (var pill in page.Actions) {
            int w = G.S(206);
            if (x + w > width && x > 0) { x = 0; y += G.S(50); }
            pill.Bounds = new Rectangle(x, y, w, G.S(40)); x += w + G.S(10);
        }
        if (page.Actions.Count > 0) y += G.S(60);
        x = 0; int rowHeight = 0;
        foreach (var t in page.Tiles) {
            // колонок столько, сколько помещается без обрезки подписей
            int columns = t.Columns != 2 ? t.Columns : width > G.S(1180) ? 3 : width < G.S(800) ? 1 : 2;
            int w = (width - gap * (columns - 1)) / columns;
            if (x + w > width + 3) { x = 0; y += rowHeight + gap; rowHeight = 0; }
            t.Bounds = new Rectangle(x, y, w, G.S(t.Height + 8));
            x += w + gap; rowHeight = Math.Max(rowHeight, t.Bounds.Height);
        }
        contentHeight = y + rowHeight + G.S(12);
        int max = Math.Max(0, contentHeight - view.Height);
        target = Math.Max(0, Math.Min(target, max)); scroll = Math.Max(0, Math.Min(scroll, max));
    }

    Rectangle Shift(Rectangle r) { r.Offset(view.X + G.S(6), view.Y - (int)scroll + (int)((1 - fade) * G.S(18))); return r; }

    protected override void OnPaint(PaintEventArgs e) {
        if (Pages.Count == 0) return;
        if (back == null || back.Width != Math.Max(1, Width) || back.Height != Math.Max(1, Height)) MakeBack();
        var g = e.Graphics;
        g.DrawImageUnscaled(back, 0, 0);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        Arrange();
        PaintSide(g);
        var page = Pages[Current];
        float head = view.X + G.S(6);
        G.Write(g, page.Name, G.Title, new RectangleF(head - G.S(3), G.S(22), view.Width, G.S(44)), G.Text, false);
        G.Write(g, page.Hint, G.Body, new RectangleF(head, G.S(66), view.Width - G.S(20), G.S(24)), G.Muted, false);

        PlaceSearch(page.Search);
        if (page.Search) {
            G.CardBox(g, searchArea, G.S(10), SearchBox.Focused ? 1f : 0f);
            Icons.Draw(g, "search", new RectangleF(searchArea.X + G.S(14), searchArea.Y + G.S(11), G.S(18), G.S(18)), G.Accent2);
        }
        var state = g.Save();
        g.SetClip(view);
        foreach (var pill in page.Actions) PaintButton(g, Shift(pill.Bounds), pill.Text, pill.Primary, pill.Glow, pill);
        foreach (var t in page.Tiles) {
            var r = Shift(t.Bounds);
            if (r.Bottom < view.Top || r.Top > view.Bottom) continue;
            PaintTile(g, t, r);
        }
        // плавное появление страницы
        if (fade < 1f) using (var veil = new SolidBrush(G.A((int)((1 - fade) * 235), G.Back))) g.FillRectangle(veil, view);
        g.Restore(state);

        bar = Rectangle.Empty;
        if (contentHeight > view.Height) {
            int h = Math.Max(G.S(40), view.Height * view.Height / contentHeight);
            int y = view.Y + (int)((view.Height - h) * scroll / (contentHeight - view.Height));
            bar = new Rectangle(view.Right - G.S(6), y, G.S(5), h);
            G.Fill(g, bar, G.S(3), grab >= 0 ? G.Accent : G.Line);
        }

        var status = new RectangleF(view.X + G.S(6), Height - G.S(52), view.Width - G.S(20), G.S(38));
        G.CardBox(g, status, G.S(10), 0);
        float left = status.X + G.S(14);
        if (Busy) {
            using (var pen = new Pen(G.Accent2, G.S(2.5f))) g.DrawArc(pen, left, status.Y + G.S(11), G.S(16), G.S(16), spin, 260);
        } else Dot(g, left + G.S(8), status.Y + G.S(19), StatusColor);
        G.Write(g, Status, G.Small, new RectangleF(left + G.S(28), status.Y, status.Width - G.S(56), status.Height), G.Text, false);
        foreach (var t in page.Tiles)
            if (t.Help != null && hover == t.MarkId) PaintHelp(g, t);
    }

    void PaintHelp(Graphics g, Tile t) {
        int width = G.S(380), pad = G.S(16), art = t.Art == null ? 0 : G.S(122);
        var size = g.MeasureString(t.Help, G.Body, width - pad * 2);
        int height = pad + G.S(30) + (int)Math.Ceiling(size.Height) + (art > 0 ? art + G.S(10) : 0) + pad;
        var mark = t.Mark;
        // под значком, а если не помещается, то над ним; всегда внутри окна
        int x = Math.Max(G.S(8), Math.Min(Width - width - G.S(8), mark.Right - width + G.S(20)));
        int y = mark.Bottom + G.S(8);
        if (y + height > Height - G.S(8)) y = mark.Top - height - G.S(8);
        y = Math.Max(G.S(8), y);
        var box = new RectangleF(x, y, width, height);
        G.Shadow(g, box, G.S(12));
        G.Shadow(g, box, G.S(12));
        G.Fill(g, box, G.S(12), G.Panel);
        G.Border(g, box, G.S(12), G.Accent);
        G.Write(g, t.Title, G.Bold, new RectangleF(x + pad - G.S(2), y + pad - G.S(4), width - pad * 2, G.S(24)), G.Accent2, false);
        using (var brush = new SolidBrush(G.Text))
            g.DrawString(t.Help, G.Body, brush, new RectangleF(x + pad, y + pad + G.S(28), width - pad * 2, size.Height + G.S(4)));
        if (art > 0) global::Help.Draw(g, t.Art, new RectangleF(x + pad, y + height - pad - art, width - pad * 2, art));
    }

    static void Dot(Graphics g, float x, float y, Color c) {
        G.Fill(g, new RectangleF(x - G.S(7), y - G.S(7), G.S(14), G.S(14)), G.S(7), G.A(45, c));
        G.Fill(g, new RectangleF(x - G.S(4), y - G.S(4), G.S(8), G.S(8)), G.S(4), c);
    }

    void PaintSide(Graphics g) {
        int width = G.S(SideWidth);
        using (var b = new SolidBrush(G.Panel)) g.FillRectangle(b, 0, 0, width, Height);
        using (var pen = new Pen(G.Line)) g.DrawLine(pen, width, 0, width, Height);
        if (Logo != null) g.DrawImage(Logo, new Rectangle(G.S(18), G.S(22), G.S(46), G.S(46)));
        Icons.Wordmark(g, G.S(78), G.S(34), G.S(19), width - G.S(94), G.Text);
        using (var pen = new Pen(G.Line)) g.DrawLine(pen, G.S(18), G.S(88), width - G.S(18), G.S(88));

        int top = G.S(104), step = Math.Min(G.S(48), (Height - top - G.S(10)) / Pages.Count);
        nav = new Rectangle[Pages.Count];
        for (int i = 0; i < Pages.Count; i++)
            nav[i] = new Rectangle(G.S(14), top + i * step, width - G.S(28), step - G.S(5));
        if (navY < 0) navY = nav[Current].Y;
        var sel = new RectangleF(nav[Current].X, navY, nav[Current].Width, nav[Current].Height);
        G.Fill(g, sel, G.S(10), G.A(40, G.Accent));
        G.Border(g, sel, G.S(10), G.A(90, G.Accent));
        G.Fill(g, new RectangleF(sel.X, sel.Y + sel.Height * 0.25f, G.S(3), sel.Height * 0.5f), G.S(1.5f), G.Accent2);

        for (int i = 0; i < Pages.Count; i++) {
            var r = nav[i];
            bool on = i == Current;
            if (!on) G.Fill(g, r, G.S(10), G.A((int)(Pages[i].Glow * 255), G.Card));
            var color = on ? G.Text : G.Mix(G.Muted, G.Text, Pages[i].Glow);
            Icons.Draw(g, Pages[i].Icon, new RectangleF(r.X + G.S(14), r.Y + (r.Height - G.S(19)) / 2f, G.S(19), G.S(19)),
                on ? G.Accent2 : color);
            G.Write(g, Pages[i].Name, on ? G.Bold : G.Body, new RectangleF(r.X + G.S(44), r.Y, r.Width - G.S(46), r.Height), color, false);
        }
    }

    public Image Logo;

    // кнопка в стиле macOS: обычная, наведение, нажатие, отключена
    void PaintButton(Graphics g, Rectangle r, string text, bool primary, float glow, object id) {
        RectangleF f = r;
        bool down = pressed == id && id != null, off = Busy;
        if (down) f.Inflate(-G.S(2), -G.S(1));
        float radius = G.S(10);
        Color top, bottom, rim, ink = G.Text;
        if (off) { top = bottom = G.Panel; rim = G.Line; ink = G.A(130, G.Muted); }
        else if (primary) {
            top = G.Mix(G.Mix(G.Accent, Color.White, 0.10f), G.Mix(G.Accent, Color.White, 0.24f), glow);
            bottom = G.Mix(G.Accent, G.Mix(G.Accent, Color.White, 0.12f), glow);
            rim = G.Mix(G.Mix(G.Accent, Color.White, 0.2f), G.Accent2, glow); ink = Color.White;
        } else {
            top = G.Mix(G.Mix(G.Card, G.Line, 0.6f), G.Line, glow); bottom = G.Mix(G.Card, G.Line, 0.35f + glow * 0.45f);
            rim = G.Mix(G.Line, G.Accent, glow * 0.8f);
        }
        if (down) { top = G.Mix(top, Color.Black, 0.18f); bottom = G.Mix(bottom, Color.Black, 0.18f); }
        if (primary && !off) for (int i = 3; i > 0; i--)
            G.Fill(g, new RectangleF(f.X - i, f.Y - i + G.S(2), f.Width + i * 2, f.Height + i * 2), radius + i, G.A((int)(9 + glow * 9), G.Accent));
        else G.Shadow(g, f, radius);
        var span = new RectangleF(f.X, f.Y - 1, f.Width, f.Height + 2);
        using (var path = G.Round(f, radius)) using (var brush = new LinearGradientBrush(span, top, bottom, 90f))
            g.FillPath(brush, path);
        G.Border(g, f, radius, rim);
        G.Write(g, text, G.Bold, f, ink, true);
    }

    void PaintTile(Graphics g, Tile t, Rectangle r) {
        G.CardBox(g, r, G.S(14), t.Glow);
        t.Hot = Rectangle.Empty;
        int right = G.S(18), mid = t.Progress >= 0 || t.Graph != null ? G.S(38) : r.Height / 2;
        if (t.HasToggle) {
            t.Hot = new Rectangle(r.Right - G.S(68), r.Y + mid - G.S(13), G.S(48), G.S(26));
            right = G.S(84);
        } else if (t.ButtonText != null) {
            t.Hot = new Rectangle(r.Right - G.S(126), r.Y + mid - G.S(17), G.S(108), G.S(34));
            right = G.S(140);
        }
        int left = G.S(20);
        if (t.Picture != null) {
            g.DrawImage(t.Picture, new Rectangle(r.X + G.S(18), r.Y + mid - G.S(16), G.S(32), G.S(32)));
            left = G.S(64);
        }
        float width = r.Width - left - right, textTop = r.Y + (t.Progress >= 0 || t.Graph != null ? G.S(12) : (r.Height - G.S(50)) / 2);
        float titleWidth = width;
        t.Mark = Rectangle.Empty;
        if (t.Help != null) {
            t.Mark = new Rectangle(r.Right - right - G.S(20), (int)textTop + G.S(3), G.S(20), G.S(20));
            titleWidth -= G.S(28);
            bool over = hover == t.MarkId;
            G.Fill(g, t.Mark, G.S(10), over ? G.Accent : G.Line);
            G.Write(g, "?", G.Bold, new RectangleF(t.Mark.X - G.S(3), t.Mark.Y, G.S(26), G.S(20)), over ? Color.White : G.Muted, true);
        }
        G.Write(g, t.Title, G.Bold, new RectangleF(r.X + left, textTop, titleWidth, G.S(26)), G.Text, false);
        float subLeft = r.X + left;
        if (!t.Dot.IsEmpty) { Dot(g, subLeft + G.S(8), textTop + G.S(38), t.Dot); subLeft += G.S(18); width -= G.S(18); }
        G.Write(g, t.Sub, G.Small, new RectangleF(subLeft, textTop + G.S(27), width, G.S(22)), G.Muted, false);
        if (t.Progress >= 0) {
            var line = new RectangleF(r.X + G.S(23), r.Bottom - G.S(22), r.Width - G.S(46), G.S(6));
            G.Fill(g, line, G.S(3), G.Line);
            line.Width = (float)(line.Width * Math.Min(1, t.Progress));
            if (line.Width >= G.S(6))
                using (var path = G.Round(line, G.S(3)))
                using (var brush = new LinearGradientBrush(new RectangleF(line.X - 1, line.Y, line.Width + 2, line.Height), G.Accent, G.Accent2, 0f))
                    g.FillPath(brush, path);
        }
        if (t.Graph != null) {
            var area = new RectangleF(r.X + G.S(20), r.Y + G.S(66), r.Width - G.S(40), r.Height - G.S(78));
            var pts = new PointF[t.Graph.Length];
            for (int i = 0; i < pts.Length; i++)
                pts[i] = new PointF(area.X + i * area.Width / (pts.Length - 1), area.Bottom - Math.Max(0, Math.Min(1, t.Graph[i])) * area.Height);
            using (var path = new GraphicsPath()) {
                path.AddLines(pts); path.AddLine(pts[pts.Length - 1], new PointF(area.Right, area.Bottom));
                path.AddLine(area.Right, area.Bottom, area.X, area.Bottom); path.CloseFigure();
                using (var fill = new SolidBrush(G.A(45, G.Accent))) g.FillPath(fill, path);
            }
            using (var pen = new Pen(G.Accent2, G.S(1.6f))) g.DrawLines(pen, pts);
        }
        if (t.HasToggle) PaintToggle(g, t);
        else if (t.ButtonText != null) PaintButton(g, t.Hot, t.ButtonText, false, t.Glow, t);
    }

    // переключатель как в iOS
    void PaintToggle(Graphics g, Tile t) {
        RectangleF r = t.Hot;
        float k = Math.Max(0, Math.Min(1, t.Knob));
        bool off = Busy || !t.Ready;
        G.Fill(g, r, r.Height / 2, G.Mix(G.Line, off ? G.Mix(G.Accent, G.Card, 0.5f) : G.Accent, k));
        float d = r.Height - G.S(6);
        float extra = pressed == (object)t ? G.S(5) : 0;
        var knob = new RectangleF(r.X + G.S(3) + (r.Width - d - G.S(6) - extra) * k, r.Y + G.S(3), d + extra, d);
        G.Fill(g, new RectangleF(knob.X, knob.Y + G.S(1.5f), knob.Width, knob.Height), d / 2, Color.FromArgb(70, 0, 0, 0));
        G.Fill(g, knob, d / 2, off ? G.Muted : G.Text);
    }

    object Hit(Point p) {
        for (int i = 0; i < nav.Length; i++) if (nav[i].Contains(p)) return Pages[i];
        if (!view.Contains(p)) return null;
        foreach (var pill in Pages[Current].Actions) if (Shift(pill.Bounds).Contains(p)) return pill;
        foreach (var t in Pages[Current].Tiles) {
            if (t.Help != null && t.Mark.Contains(p)) return t.MarkId;
            if (t.Act != null && t.Ready && t.Hot.Contains(p)) return t;
        }
        return null;
    }

    protected override void OnMouseMove(MouseEventArgs e) {
        if (grab >= 0) {
            float ratio = (float)(contentHeight - view.Height) / Math.Max(1, view.Height - bar.Height);
            target = scroll = Math.Max(0, Math.Min(contentHeight - view.Height, (e.Y - grab - view.Y) * ratio));
            Invalidate(); return;
        }
        var h = Busy ? null : Hit(e.Location);
        if (h != hover) { hover = h; Cursor = h == null ? Cursors.Default : Cursors.Hand; Animate(); }
    }
    protected override void OnMouseLeave(EventArgs e) { hover = null; if (Pages.Count > 0) Animate(); }
    protected override void OnMouseWheel(MouseEventArgs e) {
        target = Math.Max(0, Math.Min(Math.Max(0, contentHeight - view.Height), target - e.Delta * G.K * 0.7f));
        Animate();
    }
    protected override void OnMouseDown(MouseEventArgs e) {
        Focus();
        if (e.Button != MouseButtons.Left) return;
        var wide = bar; wide.Inflate(G.S(6), 0);
        if (!bar.IsEmpty && wide.Contains(e.Location)) { grab = e.Y - bar.Y; return; }
        pressed = Busy ? null : Hit(e.Location); Invalidate();
    }
    protected override void OnMouseUp(MouseEventArgs e) {
        grab = -1;
        var was = pressed; pressed = null; Invalidate();
        if (was == null || Busy || Hit(e.Location) != was) return;
        if (was is Page) Open(Pages.IndexOf((Page)was));
        else if (was is Pill) ((Pill)was).Act();
        else if (was is Tile) ((Tile)was).Act();
    }
}
