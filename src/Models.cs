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

class Tile {
    public string Title, Sub = "", ButtonText;
    public int Columns = 2, Height = 68;
    public bool HasToggle, On, Ready = true;
    public double Progress = -1;
    public Image Picture;
    public float[] Graph;        // история значений 0..1
    public string Help, Art;     // подсказка по значку «?» и схема «до и после»
    public Rectangle Mark;
    public readonly object MarkId = new object();
    public Color Dot = Color.Empty;  // индикатор состояния перед подписью
    public float Glow;          // подсветка при наведении 0..1
    public Action<Tile> Read;   // обновляет отображаемое состояние
    public Action Act;
    public float Knob;          // положение переключателя 0..1
    public Rectangle Bounds, Hot;
}

class Pill { public string Text; public bool Primary; public Action Act; public Rectangle Bounds; public float Glow; }

class Page {
    public string Name, Icon, Hint = "";
    public bool Search;          // над карточками есть поле поиска
    public float Glow;
    public List<Pill> Actions = new List<Pill>();
    public List<Tile> Tiles = new List<Tile>();
}
