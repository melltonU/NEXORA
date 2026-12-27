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

// Палитра и базовые элементы оформления NEXORA
static class G {
    public static float K = 1f;
    public static int S(float v) { return (int)Math.Round(v * K); }

    public static readonly Color
        Back = Hex(0x080D19), Panel = Hex(0x101827), Card = Hex(0x131E30), Accent = Hex(0x258BFF),
        Accent2 = Hex(0x55D6FF), Text = Hex(0xF2F6FC), Muted = Hex(0x91A6C4), Line = Hex(0x23334A),
        Warn = Hex(0xFFC457);
    static Color Hex(int rgb) { return Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255); }

    static Font Make(float size, FontStyle style) {
        var f = new Font("Segoe UI Variable Text", size, style);
        if (f.Name != "Segoe UI Variable Text") f = new Font("Segoe UI", size, style);
        return f;
    }
    public static readonly Font Body = Make(10f, FontStyle.Regular), Small = Make(8.75f, FontStyle.Regular),
        Bold = Make(10.25f, FontStyle.Bold), Title = Make(20f, FontStyle.Bold);

    public static Color A(int a, Color c) { return Color.FromArgb(Math.Max(0, Math.Min(255, a)), c); }

    public static Color Mix(Color a, Color b, float k) {
        k = Math.Max(0, Math.Min(1, k));
        return Color.FromArgb((int)(a.A + (b.A - a.A) * k), (int)(a.R + (b.R - a.R) * k),
            (int)(a.G + (b.G - a.G) * k), (int)(a.B + (b.B - a.B) * k));
    }

    public static GraphicsPath Round(RectangleF r, float radius) {
        var p = new GraphicsPath();
        float d = Math.Max(1f, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
        p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure(); return p;
    }
    public static void Fill(Graphics g, RectangleF r, float radius, Color c) {
        if (r.Width < 1 || r.Height < 1) return;
        using (var p = Round(r, radius)) using (var b = new SolidBrush(c)) g.FillPath(b, p);
    }
    public static void Border(Graphics g, RectangleF r, float radius, Color c) {
        if (r.Width < 2 || r.Height < 2) return;
        using (var p = Round(r, radius)) using (var pen = new Pen(c, Math.Max(1f, K))) g.DrawPath(pen, p);
    }
    public static void Shadow(Graphics g, RectangleF r, float radius) {
        for (int i = 4; i > 0; i--)
            Fill(g, new RectangleF(r.X - i, r.Y - i + S(3), r.Width + i * 2, r.Height + i * 2), radius + i, Color.FromArgb(11, 0, 0, 0));
    }

    // карточка: мягкая тень, заливка и тонкая граница; hover 0..1 подсвечивает
    public static void CardBox(Graphics g, RectangleF r, float radius, float hover) {
        Shadow(g, r, radius);
        Fill(g, r, radius, Mix(Card, Hex(0x17253B), hover));
        Border(g, r, radius, Mix(Line, Hex(0x33527A), hover));
    }

    public static void Write(Graphics g, string text, Font f, RectangleF r, Color c, bool center) {
        if (r.Width < 4) return;
        using (var b = new SolidBrush(c)) using (var format = new StringFormat(StringFormatFlags.NoWrap)) {
            format.LineAlignment = StringAlignment.Center;
            format.Alignment = center ? StringAlignment.Center : StringAlignment.Near;
            format.Trimming = StringTrimming.EllipsisCharacter;
            g.DrawString(text, f, b, r, format);
        }
    }
}
