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

using System.Security.Cryptography;
using System.Linq;
// Графики загрузки на «Главной», обновляются раз в секунду
partial class MainForm {
    [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long idle, out long kernel, out long user);

    readonly float[] cpuHistory = new float[60], ramHistory = new float[60];
    long lastIdle, lastTotal;
    Tile cpuTile, ramTile;
    readonly Timer monitor = new Timer { Interval = 1000 };

    static void Push<T>(T[] history, T value) {
        Array.Copy(history, 1, history, 0, history.Length - 1);
        history[history.Length - 1] = value;
    }

    void AddMonitorTiles() {
        cpuTile = Add(home, "Процессор: загрузка", "...", 2); ramTile = Add(home, "Память: загрузка", "...", 2);
        cpuTile.Graph = cpuHistory; ramTile.Graph = ramHistory;
        cpuTile.Height = ramTile.Height = 118;
    }

    void StartMonitor() {
        monitor.Tick += (s, e) => { try { Sample(); } catch (Exception) { } };
        monitor.Start();
    }

    void Sample() {
        long idle, kernel, user;
        if (GetSystemTimes(out idle, out kernel, out user)) {
            long total = kernel + user; // в kernel уже входит простой
            if (lastTotal > 0 && total > lastTotal) {
                double load = 1.0 - (double)(idle - lastIdle) / (total - lastTotal);
                Push(cpuHistory, (float)Math.Max(0, Math.Min(1, load)));
                if (cpuTile != null) cpuTile.Sub = (int)Math.Round(cpuHistory[59] * 100) + " %";
            }
            lastIdle = idle; lastTotal = total;
        }
        var m = new MemoryStatus(); m.Length = (uint)Marshal.SizeOf(typeof(MemoryStatus));
        if (GlobalMemoryStatusEx(ref m)) {
            Push(ramHistory, (float)(1.0 - (double)m.Free / m.Total));
            if (ramTile != null) ramTile.Sub = string.Format("{0:N1} из {1:N1} ГБ", (m.Total - m.Free) / 1073741824.0, m.Total / 1073741824.0);
        }
        if (ui.Current == 0 && WindowState != FormWindowState.Minimized) ui.Invalidate();
    }
}
