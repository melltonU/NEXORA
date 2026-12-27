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

// Значки и логотип рисуются линиями, поэтому выглядят одинаково на любом компьютере
static class Icons {
    static Pen Stroke(Color c, float width) {
        return new Pen(c, width) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
    }
    static PointF[] Pts(params float[] v) {
        var p = new PointF[v.Length / 2];
        for (int i = 0; i < p.Length; i++) p[i] = new PointF(v[i * 2], v[i * 2 + 1]);
        return p;
    }

    // значок в сетке 24×24
    public static void Draw(Graphics g, string name, RectangleF r, Color color) {
        var state = g.Save();
        g.TranslateTransform(r.X, r.Y); g.ScaleTransform(r.Width / 24f, r.Height / 24f);
        using (var p = Stroke(color, 1.8f)) {
            switch (name) {
                case "home":
                    g.DrawLines(p, Pts(3, 11, 12, 3.5f, 21, 11));
                    g.DrawLines(p, Pts(5.5f, 9.5f, 5.5f, 20, 18.5f, 20, 18.5f, 9.5f)); break;
                case "bolt": g.DrawPolygon(p, Pts(13, 2.5f, 5, 13.5f, 11, 13.5f, 10, 21.5f, 19, 10, 13, 10)); break;
                case "sliders":
                    g.DrawLine(p, 3, 7, 21, 7); g.DrawLine(p, 3, 17, 21, 17);
                    using (var b = new SolidBrush(G.Panel)) { g.FillEllipse(b, 13, 4, 6, 6); g.FillEllipse(b, 5, 14, 6, 6); }
                    g.DrawEllipse(p, 13, 4, 6, 6); g.DrawEllipse(p, 5, 14, 6, 6); break;
                case "download":
                    g.DrawLine(p, 12, 3, 12, 15); g.DrawLines(p, Pts(7, 10.5f, 12, 15.5f, 17, 10.5f));
                    g.DrawLines(p, Pts(4, 16, 4, 20.5f, 20, 20.5f, 20, 16)); break;
                case "trash":
                    g.DrawLine(p, 4, 6.5f, 20, 6.5f); g.DrawLines(p, Pts(9, 6.5f, 9, 3.5f, 15, 3.5f, 15, 6.5f));
                    g.DrawLines(p, Pts(6, 6.5f, 7, 20.5f, 17, 20.5f, 18, 6.5f));
                    g.DrawLine(p, 10, 10.5f, 10, 16.5f); g.DrawLine(p, 14, 10.5f, 14, 16.5f); break;
                case "folder": g.DrawPolygon(p, Pts(3, 5, 9.5f, 5, 12, 8, 21, 8, 21, 19.5f, 3, 19.5f)); break;
                case "wrench":
                    g.DrawArc(p, 11, 3, 10, 10, -15, 300);
                    using (var thick = Stroke(color, 3f)) g.DrawLine(thick, 12.5f, 11.5f, 4.5f, 19.5f); break;
                case "power": g.DrawArc(p, 4, 4.5f, 16, 16, -60, 300); g.DrawLine(p, 12, 2.5f, 12, 11); break;
                case "search": g.DrawEllipse(p, 4, 4, 12, 12); g.DrawLine(p, 14.5f, 14.5f, 20, 20); break;
                case "chip":
                    g.DrawRectangle(p, 6, 6, 12, 12); g.DrawRectangle(p, 10, 10, 4, 4);
                    foreach (var v in new[] { 9f, 15f }) {
                        g.DrawLine(p, v, 2.5f, v, 6); g.DrawLine(p, v, 18, v, 21.5f);
                        g.DrawLine(p, 2.5f, v, 6, v); g.DrawLine(p, 18, v, 21.5f, v);
                    }
                    break;
                default:
                    foreach (var y in new[] { 6f, 12f, 18f }) { g.DrawLine(p, 9, y, 20, y); g.DrawLine(p, 4, y, 4.4f, y); }
                    break;
            }
        }
        g.Restore(state);
    }

    // название NEXORA: геометрические буквы с разрядкой
    public static void Wordmark(Graphics g, float x, float y, float height, float width, Color color) {
        const float gap = 0.42f;
        float w = 0.72f * height, total = 6 * w + 5 * gap * height;
        float scale = Math.Min(1f, width / total);
        height *= scale; w *= scale;
        using (var p = Stroke(color, height * 0.17f)) {
            for (int i = 0; i < 6; i++) {
                float l = x + i * (w + gap * height), r = l + w, t = y, b = y + height, m = y + height / 2;
                switch (i) {
                    case 0: g.DrawLines(p, Pts(l, b, l, t, r, b, r, t)); break;
                    case 1: g.DrawLines(p, Pts(r, t, l, t, l, b, r, b)); g.DrawLine(p, l, m, r - w * 0.15f, m); break;
                    case 2: g.DrawLine(p, l, t, r, b); g.DrawLine(p, r, t, l, b); break;
                    case 3: g.DrawEllipse(p, l - w * 0.06f, t, w * 1.12f, height); break;
                    case 4:
                        using (var path = new GraphicsPath()) {
                            float mid = y + height * 0.54f, d = mid - t;
                            path.AddLine(l, b, l, t); path.AddLine(l, t, r - d / 2, t);
                            path.AddArc(r - d, t, d, d, 270, 180); path.AddLine(r - d / 2, mid, l, mid);
                            g.DrawPath(p, path);
                        }
                        g.DrawLine(p, l + w * 0.5f, y + height * 0.54f, r, b); break;
                    default:
                        g.DrawLines(p, Pts(l, b, l + w / 2, t, r, b));
                        g.DrawLine(p, l + w * 0.2f, y + height * 0.66f, r - w * 0.2f, y + height * 0.66f); break;
                }
            }
        }
    }
}
