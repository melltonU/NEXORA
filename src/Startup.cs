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

class Startup {
    public string Name; public RegistryKey Hive; public string Approved;
    const string Base = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\";

    public bool Enabled {
        get {
            using (var k = Hive.OpenSubKey(Base + Approved)) {
                var v = k == null ? null : k.GetValue(Name) as byte[];
                return v == null || v.Length == 0 || (v[0] & 1) == 0;
            }
        }
    }

    // так же, как в диспетчере задач: запись не удаляется, а помечается
    public void Set(bool on) {
        using (var k = Hive.CreateSubKey(Base + Approved)) {
            var v = new byte[12];
            v[0] = (byte)(on ? 2 : 3);
            if (!on) BitConverter.GetBytes(DateTime.Now.ToFileTime()).CopyTo(v, 4);
            k.SetValue(Name, v, RegistryValueKind.Binary);
        }
    }

    static void FromRun(List<Startup> list, RegistryKey hive, string path, string approved) {
        using (var k = hive.OpenSubKey(path)) {
            if (k == null) return;
            foreach (var n in k.GetValueNames())
                if (n.Length > 0) list.Add(new Startup { Name = n, Hive = hive, Approved = approved });
        }
    }

    static void FromFolder(List<Startup> list, RegistryKey hive, Environment.SpecialFolder folder) {
        string dir = Environment.GetFolderPath(folder);
        if (dir.Length == 0 || !Directory.Exists(dir)) return;
        foreach (var f in Directory.GetFiles(dir)) {
            string n = Path.GetFileName(f);
            if (!n.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase))
                list.Add(new Startup { Name = n, Hive = hive, Approved = "StartupFolder" });
        }
    }

    public static List<Startup> All() {
        var list = new List<Startup>();
        FromRun(list, Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Run", "Run");
        FromRun(list, Registry.LocalMachine, @"Software\Microsoft\Windows\CurrentVersion\Run", "Run");
        FromRun(list, Registry.LocalMachine, @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run", "Run32");
        FromFolder(list, Registry.CurrentUser, Environment.SpecialFolder.Startup);
        FromFolder(list, Registry.LocalMachine, Environment.SpecialFolder.CommonStartup);
        return list;
    }
}
