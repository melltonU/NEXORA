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
    static string Reg(string key, string value) {
        var v = Registry.GetValue(key, value, null);
        return v == null ? null : v.ToString();
    }

    // true = функция Windows включена (как в исходном батнике)
    static bool SysOn(int i) {
        const string CV = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\";
        const string POL = @"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\";
        const string CP = @"HKEY_CURRENT_USER\Control Panel\";
        const string CCS = @"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\";
        switch (i) {
            case 0: return Reg(CV + "BackgroundAccessApplications", "GlobalUserDisabled") != "1";
            case 1: return Reg(POL + @"Windows\DeliveryOptimization", "DODownloadMode") != "0";
            case 2: return Reg(POL + "Edge", "StartupBoostEnabled") != "0";
            case 3: return Reg(CCS + "Power", "HibernateEnabled") == "1";
            case 4: return Reg(CCS + @"Session Manager\Power", "HiberbootEnabled") == "1";
            case 5: return Reg(POL + @"Windows\DataCollection", "AllowTelemetry") != "0";
            case 6: return Reg(@"HKEY_CURRENT_USER\SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot") != "1";
            case 7: return Reg(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", "ConsentPromptBehaviorAdmin") != "0";
            case 8: return Reg(CP + "Desktop", "MenuShowDelay") != "20";
            case 9: return Reg(CP + "Desktop", "JPEGImportQuality") != "100";
            case 10: return Reg(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\PolicyManager\current\device\Education", "IsEducationEnvironment") != "1";
            case 11: return Reg(CP + "Mouse", "MouseSpeed") == "1";
            default: return Reg(CP + @"Accessibility\StickyKeys", "Flags") != "506";
        }
    }

    static bool ExpOn(string key) {
        const string EX = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer";
        const string CLS = @"HKEY_CURRENT_USER\Software\Classes\CLSID\";
        const string PIN = "System.IsPinnedToNameSpaceTree";
        const string BIN = "{645FF040-5081-101B-9F08-00AA002F954E}";
        switch (key) {
            case "Open": return Reg(EX + @"\Advanced", "LaunchTo") == "1";
            case "Home": return Reg(CLS + "{f874310e-b6b7-47dc-bc84-b9e6b38f5903}", PIN) != "0";
            case "Gallery": return Reg(CLS + "{e88865ea-0e1c-4e20-9aa6-edcd0212c87c}", PIN) != "0";
            case "Network": return Reg(CLS + "{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}", PIN) != "0";
            case "Recycle": return Reg(CLS + BIN, PIN) == "1";
            case "Desk": return Reg(EX + @"\HideDesktopIcons\NewStartPanel", BIN) == "1";
            case "Compact": return Reg(EX + @"\Advanced", "UseCompactMode") == "1";
            case "Privacy": return Reg(EX, "ShowRecent") != "0";
            default:
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32"))
                    return k != null;
        }
    }
}
