static class Data {
public static string[][] Sys = {new[]{@"BackApps",@"Фоновые UWP-приложения",@"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications"" /v GlobalUserDisabled /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Search"" /v BackgroundAppGlobalToggle /t REG_DWORD /d 0 /f >nul
reg add ""HKLM\SYSTEM\CurrentControlSet\Services\embeddedmode"" /v Start /t REG_DWORD /d 4 /f >nul",@"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications"" /v GlobalUserDisabled /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Search"" /v BackgroundAppGlobalToggle /t REG_DWORD /d 1 /f >nul
reg add ""HKLM\SYSTEM\CurrentControlSet\Services\embeddedmode"" /v Start /t REG_DWORD /d 3 /f >nul"},new[]{@"DelOpt",@"Оптимизация доставки",@"cmd /c ""reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization"" /v DODownloadMode /t REG_DWORD /d 0 /f"" >nul 2>&1
cmd /c ""sc config DoSvc start= disabled"" >nul 2>&1
cmd /c ""net stop DoSvc"" >nul 2>&1",@"cmd /c ""reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization"" /v DODownloadMode /f"" >nul 2>&1
cmd /c ""sc config DoSvc start= demand"" >nul 2>&1
cmd /c ""net start DoSvc"" >nul 2>&1"},new[]{@"Edge",@"Ускоренный запуск Edge",@"reg add ""HKLM\SOFTWARE\Policies\Microsoft\Edge"" /v StartupBoostEnabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Edge"" /v BackgroundModeEnabled /t REG_DWORD /d 0 /f >nul 2>&1",@"reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Edge"" /v StartupBoostEnabled /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Edge"" /v BackgroundModeEnabled /f >nul 2>&1"},new[]{@"Hiber",@"Гибернация",@"reg add ""HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Power"" /v HiberbootEnabled /t REG_DWORD /d 0 /f >nul 2>&1
powercfg /h off >nul 2>&1",@"powercfg /h on >nul 2>&1"},new[]{@"FastBoot",@"Быстрый запуск",@"reg add ""HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Power"" /v HiberbootEnabled /t REG_DWORD /d 0 /f >nul 2>&1",@"powercfg /h on >nul 2>&1
reg add ""HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Power"" /v HiberbootEnabled /t REG_DWORD /d 1 /f >nul 2>&1"},new[]{@"Tele",@"Телеметрия, реклама, геолокация",@"sc config DiagTrack start= disabled >nul 2>&1
sc stop DiagTrack >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"" /v AllowTelemetry /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement"" /v ScoobeSystemSettingEnabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\SQMClient\Windows"" /v CEIPEnable /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338389Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338387Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338393Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-353694Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-353696Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-310093Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SystemPaneSuggestionsEnabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SilentInstalledAppsEnabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat"" /v AITEnable /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy"" /v TailoredExperiencesWithDiagnosticDataEnabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo"" /v Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Input\TIPC"" /v Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\TabletPC"" /v PreventHandwritingDataSharing /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\HandwritingErrorReports"" /v PreventHandwritingErrorReports /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Siuf\Rules"" /v NumberOfSIUFInPeriod /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location"" /v Value /t REG_SZ /d ""Deny"" /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\Personalization"" /v NoLockScreenCamera /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\Windows\Windows Error Reporting"" /v Disabled /t REG_DWORD /d 1 /f >nul 2>&1",@"sc config DiagTrack start= auto >nul 2>&1
sc start DiagTrack >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"" /v AllowTelemetry /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement"" /v ScoobeSystemSettingEnabled /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\SQMClient\Windows"" /v CEIPEnable /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338389Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338387Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338393Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-353694Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-353696Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-310093Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SystemPaneSuggestionsEnabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SilentInstalledAppsEnabled /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat"" /v AITEnable /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy"" /v TailoredExperiencesWithDiagnosticDataEnabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo"" /v Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Input\TIPC"" /v Enabled /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\TabletPC"" /v PreventHandwritingDataSharing /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\HandwritingErrorReports"" /v PreventHandwritingErrorReports /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Siuf\Rules"" /v NumberOfSIUFInPeriod /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location"" /v Value /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\Personalization"" /v NoLockScreenCamera /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Microsoft\Windows\Windows Error Reporting"" /v Disabled /f >nul 2>&1"},new[]{@"Copilot",@"Windows Copilot AI",@"reg add ""HKCU\SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot"" /v TurnOffWindowsCopilot /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKCU\SOFTWARE\Policies\Microsoft\Windows\WindowsAI"" /v DisableAIDataAnalysis /t REG_DWORD /d 1 /f >nul 2>&1",@"reg delete ""HKCU\SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot"" /v TurnOffWindowsCopilot /f >nul 2>&1
reg delete ""HKCU\SOFTWARE\Policies\Microsoft\Windows\WindowsAI"" /v DisableAIDataAnalysis /f >nul 2>&1"},new[]{@"UAC",@"Запросы UAC (защита)",@"reg add ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"" /v PromptOnSecureDesktop /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"" /v ConsentPromptBehaviorAdmin /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"" /v EnableLUA /t REG_DWORD /d 1 /f >nul 2>&1",@"reg add ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"" /v PromptOnSecureDesktop /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"" /v ConsentPromptBehaviorAdmin /t REG_DWORD /d 5 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"" /v EnableLUA /t REG_DWORD /d 1 /f >nul 2>&1"},new[]{@"MenuDelay",@"Задержка меню",@"reg add ""HKCU\Control Panel\Desktop"" /v MenuShowDelay /t REG_SZ /d 20 /f >nul 2>&1
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe",@"reg add ""HKCU\Control Panel\Desktop"" /v MenuShowDelay /t REG_SZ /d 400 /f >nul 2>&1
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe"},new[]{@"WallComp",@"Сжатие обоев",@"reg add ""HKCU\Control Panel\Desktop"" /v JPEGImportQuality /t REG_DWORD /d 100 /f >nul 2>&1
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe",@"reg delete ""HKCU\Control Panel\Desktop"" /v JPEGImportQuality /f >nul 2>&1
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe"},new[]{@"RecSec",@"Раздел «Рекомендуем»",@"reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\Explorer"" /v HideRecommendedSection /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\PolicyManager\current\device\Start"" /v HideRecommendedSection /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\PolicyManager\current\device\Education"" /v IsEducationEnvironment /t REG_DWORD /d 1 /f >nul 2>&1
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe",@"reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\Explorer"" /v HideRecommendedSection /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Microsoft\PolicyManager\current\device\Start"" /v HideRecommendedSection /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Microsoft\PolicyManager\current\device\Education"" /v IsEducationEnvironment /f >nul 2>&1
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe"},new[]{@"Mouse",@"Ускорение мыши",@"reg add ""HKCU\Control Panel\Mouse"" /v MouseSpeed /t REG_SZ /d 0 /f >nul
reg add ""HKCU\Control Panel\Mouse"" /v MouseThreshold1 /t REG_SZ /d 0 /f >nul
reg add ""HKCU\Control Panel\Mouse"" /v MouseThreshold2 /t REG_SZ /d 0 /f >nul
powershell -NoProfile -Command ""$code='using System.Runtime.InteropServices; public class W32 { [DllImport(\""user32.dll\"")] public static extern bool SystemParametersInfo(uint a, uint b, int[] c, uint d); }'; Add-Type -TypeDefinition $code; $p=[int[]]@(0,0,0); [W32]::SystemParametersInfo(4,0,$p,3)"" >nul 2>&1",@"reg add ""HKCU\Control Panel\Mouse"" /v MouseSpeed /t REG_SZ /d 1 /f >nul
reg add ""HKCU\Control Panel\Mouse"" /v MouseThreshold1 /t REG_SZ /d 6 /f >nul
reg add ""HKCU\Control Panel\Mouse"" /v MouseThreshold2 /t REG_SZ /d 10 /f >nul
powershell -NoProfile -Command ""$code='using System.Runtime.InteropServices; public class W32 { [DllImport(\""user32.dll\"")] public static extern bool SystemParametersInfo(uint a, uint b, int[] c, uint d); }'; Add-Type -TypeDefinition $code; $p=[int[]]@(6,10,1); [W32]::SystemParametersInfo(4,0,$p,3)"" >nul 2>&1"},new[]{@"Sticky",@"Залипание клавиш",@"reg add ""HKCU\Control Panel\Accessibility\StickyKeys"" /v Flags /t REG_SZ /d 506 /f >nul 2>&1
reg add ""HKCU\Control Panel\Accessibility\Keyboard Response"" /v Flags /t REG_SZ /d 122 /f >nul 2>&1
reg add ""HKCU\Control Panel\Accessibility\ToggleKeys"" /v Flags /t REG_SZ /d 58 /f >nul 2>&1",@"reg add ""HKCU\Control Panel\Accessibility\StickyKeys"" /v Flags /t REG_SZ /d 510 /f >nul 2>&1
reg add ""HKCU\Control Panel\Accessibility\Keyboard Response"" /v Flags /t REG_SZ /d 126 /f >nul 2>&1
reg add ""HKCU\Control Panel\Accessibility\ToggleKeys"" /v Flags /t REG_SZ /d 62 /f >nul 2>&1"}};
public static string[][] Apps = {new[]{@"Камера",@"WindowsCamera",@"call :RemoveApp ""Microsoft.WindowsCamera""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Dev Home",@"DevHome",@"call :RemoveApp ""Microsoft.Windows.DevHome""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Центр отзывов",@"WindowsFeedbackHub",@"call :RemoveApp ""Microsoft.WindowsFeedbackHub""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Microsoft 365 Copilot",@"Copilot|Windows.Ai",@"taskkill /f /im msedgewebview2.exe >nul 2>&1
taskkill /f /im msedge.exe >nul 2>&1

reg add ""HKCU\Software\Policies\Microsoft\Windows\WindowsCopilot"" /v ""TurnOffWindowsCopilot"" /t REG_DWORD /d 1 /f >nul
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot"" /v ""TurnOffWindowsCopilot"" /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v ShowCopilotButton /t REG_DWORD /d 0 /f >nul

winget uninstall --name ""Microsoft 365 Copilot"" --silent --accept-source-agreements >nul 2>&1
winget uninstall --name ""Copilot"" --silent --accept-source-agreements >nul 2>&1

powershell -NoProfile -Command ""Get-AppxPackage -AllUsers | Where-Object { $_.Name -match 'Copilot|Windows.Ai' } | ForEach-Object { Remove-AppxPackage -Package $_.PackageFullName -AllUsers -ErrorAction SilentlyContinue }"" >nul 2>&1
powershell -NoProfile -Command ""Get-AppxProvisionedPackage -Online | Where-Object { $_.DisplayName -match 'Copilot|Windows.Ai' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue"" >nul 2>&1

"},new[]{@"Поиск Bing в меню «Пуск»",@"@bing",@"powershell -NoProfile -Command ""Get-AppxPackage *BingSearch* -AllUsers | Remove-AppxPackage -AllUsers"" >nul 2>&1
powershell -NoProfile -Command ""Get-AppxProvisionedPackage -Online | Where-Object { $_.DisplayName -like '*BingSearch*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue"" >nul 2>&1
reg add ""HKCU\Software\Policies\Microsoft\Windows\Explorer"" /v DisableSearchBoxSuggestions /t REG_DWORD /d 1 /f >nul
"},new[]{@"Clipchamp",@"Clipchamp",@"call :RemoveApp ""Clipchamp.Clipchamp""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Новости",@"BingNews",@"call :RemoveApp ""Microsoft.BingNews""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Teams",@"MSTeams",@"taskkill /f /im msteams.exe >nul 2>&1
call :RemoveApp ""MSTeams""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Microsoft To Do",@"Todos",@"taskkill /f /im Todo.exe >nul 2>&1
call :RemoveApp ""Microsoft.Todos""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Outlook (новый)",@"OutlookForWindows",@"taskkill /f /im olk.exe >nul 2>&1
call :RemoveApp ""Microsoft.OutlookForWindows""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Power Automate",@"PowerAutomateDesktop",@"taskkill /f /im PowerAutomate.exe >nul 2>&1
taskkill /f /im PAD.Console.Host.exe >nul 2>&1
taskkill /f /im PAD.DesktopBehavior.exe >nul 2>&1
call :RemoveApp ""Microsoft.PowerAutomateDesktop""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Быстрая помощь",@"QuickAssist",@"call :RemoveApp ""MicrosoftCorporationII.QuickAssist""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Пасьянсы",@"SolitaireCollection",@"call :RemoveApp ""Microsoft.MicrosoftSolitaireCollection""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Запись звука",@"WindowsSoundRecorder",@"call :RemoveApp ""Microsoft.WindowsSoundRecorder""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"},new[]{@"Записки",@"StickyNotes",@"call :RemoveApp ""Microsoft.MicrosoftStickyNotes""
exit /b
:RemoveApp
powershell -NoProfile -Command ""Get-AppxPackage -Name '*%~1*' -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object { $_.DisplayName -like '*%~1*' } | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue }"" >nul 2>&1
exit /b"}};
public static string[][] Exp = {new[]{@"Проводник открывается на",@"Open",@"«Этот компьютер»",@"«Главная»",@"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v LaunchTo /t REG_DWORD /d 2 /f >nul",@"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v LaunchTo /t REG_DWORD /d 1 /f >nul"},new[]{@"Кнопка «Главная»",@"Home",@"видна",@"скрыта",@"reg add ""HKCU\Software\Classes\CLSID\{f874310e-b6b7-47dc-bc84-b9e6b38f5903}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 0 /f >nul",@"reg add ""HKCU\Software\Classes\CLSID\{f874310e-b6b7-47dc-bc84-b9e6b38f5903}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 1 /f >nul"},new[]{@"Кнопка «Галерея»",@"Gallery",@"видна",@"скрыта",@"reg add ""HKCU\Software\Classes\CLSID\{e88865ea-0e1c-4e20-9aa6-edcd0212c87c}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 0 /f >nul",@"reg add ""HKCU\Software\Classes\CLSID\{e88865ea-0e1c-4e20-9aa6-edcd0212c87c}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 1 /f >nul"},new[]{@"Кнопка «Сеть»",@"Network",@"видна",@"скрыта",@"reg add ""HKCU\Software\Classes\CLSID\{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 0 /f >nul",@"reg add ""HKCU\Software\Classes\CLSID\{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 1 /f >nul"},new[]{@"Корзина в боковой панели",@"Recycle",@"показана",@"скрыта",@"reg add ""HKCU\Software\Classes\CLSID\{645FF040-5081-101B-9F08-00AA002F954E}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 0 /f >nul",@"reg add ""HKCU\Software\Classes\CLSID\{645FF040-5081-101B-9F08-00AA002F954E}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 1 /f >nul"},new[]{@"Корзина на рабочем столе",@"Desk",@"скрыта",@"видна",@"reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\HideDesktopIcons\NewStartPanel"" /v ""{645FF040-5081-101B-9F08-00AA002F954E}"" /f >nul",@"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\HideDesktopIcons\NewStartPanel"" /v ""{645FF040-5081-101B-9F08-00AA002F954E}"" /t REG_DWORD /d 1 /f >nul"},new[]{@"Компактный вид",@"Compact",@"включён",@"выключен",@"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v UseCompactMode /t REG_DWORD /d 0 /f >nul",@"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v UseCompactMode /t REG_DWORD /d 1 /f >nul"},new[]{@"Недавние и частые файлы",@"Privacy",@"показываются",@"скрыты",@"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowRecent /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowFrequent /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowCloudFilesInQuickAccess /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v Start_TrackDocs /t REG_DWORD /d 0 /f >nul",@"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowRecent /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowFrequent /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowCloudFilesInQuickAccess /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v Start_TrackDocs /t REG_DWORD /d 1 /f >nul"},new[]{@"Контекстное меню",@"Ctx",@"классическое",@"новое",@"reg delete ""HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}"" /f >nul 2>&1",@"reg add ""HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32"" /ve /f >nul"}};
public const string ApplyAll = @"powershell -NoProfile -Command ""$schemes = powercfg /l | Where-Object { $_ -match 'e9a42b02-d5df-448d-aa00-03f14749eb61|Ultimate|\u041c\u0430\u043a\u0441\u0438\u043c\u0430\u043b\u044c\u043d\u0430\u044f' }; if (-not $schemes) { $new = powercfg -duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61; $guid = $new -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /setactive $guid } else { $keep = $schemes | Select-Object -First 1; $guid = $keep -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /setactive $guid; $remove = $schemes | Select-Object -Skip 1; if ($remove) { foreach ($s in $remove) { $delGuid = $s -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /delete $delGuid } } }"" >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications"" /v GlobalUserDisabled /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Search"" /v BackgroundAppGlobalToggle /t REG_DWORD /d 0 /f >nul
reg add ""HKLM\SYSTEM\CurrentControlSet\Services\embeddedmode"" /v Start /t REG_DWORD /d 4 /f >nul
cmd /c ""reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization"" /v DODownloadMode /t REG_DWORD /d 0 /f"" >nul 2>&1
cmd /c ""sc config DoSvc start= disabled"" >nul 2>&1
cmd /c ""net stop DoSvc"" >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Edge"" /v StartupBoostEnabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Edge"" /v BackgroundModeEnabled /t REG_DWORD /d 0 /f >nul 2>&1
sc config DiagTrack start= disabled >nul 2>&1
sc stop DiagTrack >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"" /v AllowTelemetry /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement"" /v ScoobeSystemSettingEnabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\SQMClient\Windows"" /v CEIPEnable /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338389Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338387Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338393Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-353694Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-353696Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-310093Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SystemPaneSuggestionsEnabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SilentInstalledAppsEnabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat"" /v AITEnable /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy"" /v TailoredExperiencesWithDiagnosticDataEnabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo"" /v Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Input\TIPC"" /v Enabled /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\TabletPC"" /v PreventHandwritingDataSharing /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\HandwritingErrorReports"" /v PreventHandwritingErrorReports /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Siuf\Rules"" /v NumberOfSIUFInPeriod /t REG_DWORD /d 0 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location"" /v Value /t REG_SZ /d ""Deny"" /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\Personalization"" /v NoLockScreenCamera /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\Windows\Windows Error Reporting"" /v Disabled /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKCU\SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot"" /v TurnOffWindowsCopilot /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKCU\SOFTWARE\Policies\Microsoft\Windows\WindowsAI"" /v DisableAIDataAnalysis /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKCU\Control Panel\Mouse"" /v MouseSpeed /t REG_SZ /d 0 /f >nul
reg add ""HKCU\Control Panel\Mouse"" /v MouseThreshold1 /t REG_SZ /d 0 /f >nul
reg add ""HKCU\Control Panel\Mouse"" /v MouseThreshold2 /t REG_SZ /d 0 /f >nul
powershell -NoProfile -Command ""$code='using System.Runtime.InteropServices; public class W32 { [DllImport(\""user32.dll\"")] public static extern bool SystemParametersInfo(uint a, uint b, int[] c, uint d); }'; Add-Type -TypeDefinition $code; $p=[int[]]@(0,0,0); [W32]::SystemParametersInfo(4,0,$p,3)"" >nul 2>&1
reg add ""HKCU\Control Panel\Accessibility\StickyKeys"" /v Flags /t REG_SZ /d 506 /f >nul 2>&1
reg add ""HKCU\Control Panel\Accessibility\Keyboard Response"" /v Flags /t REG_SZ /d 122 /f >nul 2>&1
reg add ""HKCU\Control Panel\Accessibility\ToggleKeys"" /v Flags /t REG_SZ /d 58 /f >nul 2>&1
reg add ""HKCU\Control Panel\Desktop"" /v MenuShowDelay /t REG_SZ /d 20 /f >nul 2>&1
reg add ""HKCU\Control Panel\Desktop"" /v JPEGImportQuality /t REG_DWORD /d 100 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\Explorer"" /v HideRecommendedSection /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\PolicyManager\current\device\Start"" /v HideRecommendedSection /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\PolicyManager\current\device\Education"" /v IsEducationEnvironment /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Power"" /v HiberbootEnabled /t REG_DWORD /d 0 /f >nul 2>&1
powercfg /h off >nul 2>&1
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe";
public const string RestoreAll = @"powershell -NoProfile -Command ""$schemes = powercfg /l | Where-Object { $_ -match '381b4222-f694-41f0-9685-ff5bb260df2e|Balanced|\u0421\u0431\u0430\u043b\u0430\u043d\u0441\u0438\u0440\u043e\u0432\u0430\u043d\u043d\u0430\u044f' }; if (-not $schemes) { $new = powercfg -duplicatescheme 381b4222-f694-41f0-9685-ff5bb260df2e; $guid = $new -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /setactive $guid } else { $keep = $schemes | Select-Object -First 1; $guid = $keep -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /setactive $guid }"" >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications"" /v GlobalUserDisabled /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Search"" /v BackgroundAppGlobalToggle /t REG_DWORD /d 1 /f >nul
reg add ""HKLM\SYSTEM\CurrentControlSet\Services\embeddedmode"" /v Start /t REG_DWORD /d 3 /f >nul
cmd /c ""reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization"" /v DODownloadMode /f"" >nul 2>&1
cmd /c ""sc config DoSvc start= demand"" >nul 2>&1
cmd /c ""net start DoSvc"" >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Edge"" /v StartupBoostEnabled /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Edge"" /v BackgroundModeEnabled /f >nul 2>&1
sc config DiagTrack start= auto >nul 2>&1
sc start DiagTrack >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"" /v AllowTelemetry /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement"" /v ScoobeSystemSettingEnabled /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\SQMClient\Windows"" /v CEIPEnable /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338389Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338387Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338393Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-353694Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-353696Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-310093Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SystemPaneSuggestionsEnabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SilentInstalledAppsEnabled /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\AppCompat"" /v AITEnable /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy"" /v TailoredExperiencesWithDiagnosticDataEnabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo"" /v Enabled /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Input\TIPC"" /v Enabled /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\TabletPC"" /v PreventHandwritingDataSharing /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\HandwritingErrorReports"" /v PreventHandwritingErrorReports /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Siuf\Rules"" /v NumberOfSIUFInPeriod /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location"" /v Value /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\Personalization"" /v NoLockScreenCamera /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Microsoft\Windows\Windows Error Reporting"" /v Disabled /f >nul 2>&1
reg delete ""HKCU\SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot"" /v TurnOffWindowsCopilot /f >nul 2>&1
reg delete ""HKCU\SOFTWARE\Policies\Microsoft\Windows\WindowsAI"" /v DisableAIDataAnalysis /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"" /v PromptOnSecureDesktop /t REG_DWORD /d 1 /f >nul 2>&1
reg add ""HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"" /v ConsentPromptBehaviorAdmin /t REG_DWORD /d 5 /f >nul 2>&1
reg add ""HKCU\Control Panel\Mouse"" /v MouseSpeed /t REG_SZ /d 1 /f >nul
reg add ""HKCU\Control Panel\Mouse"" /v MouseThreshold1 /t REG_SZ /d 6 /f >nul
reg add ""HKCU\Control Panel\Mouse"" /v MouseThreshold2 /t REG_SZ /d 10 /f >nul
powershell -NoProfile -Command ""$code='using System.Runtime.InteropServices; public class W32 { [DllImport(\""user32.dll\"")] public static extern bool SystemParametersInfo(uint a, uint b, int[] c, uint d); }'; Add-Type -TypeDefinition $code; $p=[int[]]@(6,10,1); [W32]::SystemParametersInfo(4,0,$p,3)"" >nul 2>&1
reg add ""HKCU\Control Panel\Accessibility\StickyKeys"" /v Flags /t REG_SZ /d 510 /f >nul 2>&1
reg add ""HKCU\Control Panel\Accessibility\Keyboard Response"" /v Flags /t REG_SZ /d 126 /f >nul 2>&1
reg add ""HKCU\Control Panel\Accessibility\ToggleKeys"" /v Flags /t REG_SZ /d 62 /f >nul 2>&1
reg add ""HKCU\Control Panel\Desktop"" /v MenuShowDelay /t REG_SZ /d 400 /f >nul 2>&1
reg delete ""HKCU\Control Panel\Desktop"" /v JPEGImportQuality /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\Explorer"" /v HideRecommendedSection /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Microsoft\PolicyManager\current\device\Start"" /v HideRecommendedSection /f >nul 2>&1
reg delete ""HKLM\SOFTWARE\Microsoft\PolicyManager\current\device\Education"" /v IsEducationEnvironment /f >nul 2>&1
powercfg /h on >nul 2>&1
reg add ""HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Power"" /v HiberbootEnabled /t REG_DWORD /d 1 /f >nul 2>&1
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe";
public const string PowerHigh = @"powershell -NoProfile -Command ""$schemes = powercfg /l | Where-Object { $_ -match '8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c|High|\u0412\u044b\u0441\u043e\u043a\u0430\u044f' }; if (-not $schemes) { $new = powercfg -duplicatescheme 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c; $guid = $new -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /setactive $guid } else { $keep = $schemes | Select-Object -First 1; $guid = $keep -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /setactive $guid; $remove = $schemes | Select-Object -Skip 1; if ($remove) { foreach ($s in $remove) { $delGuid = $s -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /delete $delGuid } } }"" >nul 2>&1";
public const string PowerUlt = @"powershell -NoProfile -Command ""$schemes = powercfg /l | Where-Object { $_ -match 'e9a42b02-d5df-448d-aa00-03f14749eb61|Ultimate|\u041c\u0430\u043a\u0441\u0438\u043c\u0430\u043b\u044c\u043d\u0430\u044f' }; if (-not $schemes) { $new = powercfg -duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61; $guid = $new -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /setactive $guid } else { $keep = $schemes | Select-Object -First 1; $guid = $keep -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /setactive $guid; $remove = $schemes | Select-Object -Skip 1; if ($remove) { foreach ($s in $remove) { $delGuid = $s -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /delete $delGuid } } }"" >nul 2>&1";
public const string PowerBal = @"powershell -NoProfile -Command ""$schemes = powercfg /l | Where-Object { $_ -match '381b4222-f694-41f0-9685-ff5bb260df2e|Balanced|\u0421\u0431\u0430\u043b\u0430\u043d\u0441\u0438\u0440\u043e\u0432\u0430\u043d\u043d\u0430\u044f' }; if (-not $schemes) { $new = powercfg -duplicatescheme 381b4222-f694-41f0-9685-ff5bb260df2e; $guid = $new -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /setactive $guid } else { $keep = $schemes | Select-Object -First 1; $guid = $keep -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /setactive $guid; $remove = $schemes | Select-Object -Skip 1; if ($remove) { foreach ($s in $remove) { $delGuid = $s -replace '.*([0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}).*', '$1'; powercfg /delete $delGuid } } }"" >nul 2>&1";
public const string Taskbar = @"reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Taskband"" /v Favorites /f >nul 2>&1
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Taskband"" /v FavoritesResolve /f >nul 2>&1
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe";
public const string Cleanup = @"echo.
echo    System Cleanup...
echo    ----------------------------------------------
call :CleanStep ""%temp%"" ""User Temp Files""
call :CleanStep ""%windir%\Temp"" ""Windows Temp Files""
call :CleanStep ""%windir%\Prefetch"" ""Windows Prefetch""

echo.
echo    Windows Update Cache:
net stop wuauserv >nul 2>&1
net stop bits >nul 2>&1
call :CalcAndClean ""%windir%\SoftwareDistribution\Download""
net start wuauserv >nul 2>&1
net start bits >nul 2>&1

call :CleanStep ""%localappdata%\D3DSCache"" ""DirectX Shader Cache""

echo.
echo    Recycle Bin:
powershell -NoProfile -Command ""Clear-RecycleBin -Force -ErrorAction SilentlyContinue"" >nul 2>&1
echo  Cleared.

echo.
echo    Event Logs:
for /F ""tokens=*"" %%1 in ('wevtutil.exe el') do (
    wevtutil.exe cl ""%%1"" >nul 2>&1
)
echo  Cleared.

echo.
echo    Cleanup Complete!

exit /b
:CleanStep
echo.
echo    %~2:
if exist ""%~1"" (
    call :CalcAndClean ""%~1""
) else (
    echo  Not found/Already clean.
)
exit /b
:CalcAndClean
if not exist ""%~1"" exit /b
for /f ""usebackq tokens=*"" %%a in (`powershell -NoProfile -Command ""try { $x = Get-ChildItem -Path '%~1' -Recurse -File -Force -ErrorAction SilentlyContinue | Measure-Object -Property Length -Sum; '{0} files ({1:N2} MB)' -f $x.Count, ($x.Sum / 1MB) } catch { '0 files (0.00 MB)' }""`) do set ""info=%%a""
del /f /s /q ""%~1\*"" >nul 2>&1
for /d %%x in (""%~1\*"") do rd /s /q ""%%x"" >nul 2>&1
echo  Deleted: !info!
exit /b";
public const string PowerQuery = @"$a = powercfg /getactivescheme; if ($a -match '8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c|High|\u0412\u044b\u0441\u043e\u043a\u0430\u044f') { Write-Output '1' } elseif ($a -match 'e9a42b02-d5df-448d-aa00-03f14749eb61|Ultimate|\u041c\u0430\u043a\u0441\u0438\u043c\u0430\u043b\u044c\u043d\u0430\u044f') { Write-Output '2' } else { Write-Output '0' }";
public const string RemoveAll = @"echo.

taskkill /f /im PowerAutomate.exe >nul 2>&1
taskkill /f /im PAD.Console.Host.exe >nul 2>&1
taskkill /f /im PAD.DesktopBehavior.exe >nul 2>&1
taskkill /f /im Todo.exe >nul 2>&1
taskkill /f /im msteams.exe >nul 2>&1
taskkill /f /im olk.exe >nul 2>&1
taskkill /f /im msedgewebview2.exe >nul 2>&1
taskkill /f /im msedge.exe >nul 2>&1

winget uninstall --name ""Microsoft 365 Copilot"" --silent --accept-source-agreements >nul 2>&1
winget uninstall --name ""Copilot"" --silent --accept-source-agreements >nul 2>&1

reg add ""HKCU\Software\Policies\Microsoft\Windows\WindowsCopilot"" /v ""TurnOffWindowsCopilot"" /t REG_DWORD /d 1 /f >nul
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot"" /v ""TurnOffWindowsCopilot"" /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v ShowCopilotButton /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Policies\Microsoft\Windows\Explorer"" /v DisableSearchBoxSuggestions /t REG_DWORD /d 1 /f >nul

powershell -NoProfile -Command ""$apps = '*WindowsCamera*,*DevHome*,*WindowsFeedbackHub*,*Clipchamp*,*BingNews*,*MSTeams*,*Todos*,*OutlookForWindows*,*PowerAutomateDesktop*,*QuickAssist*,*SolitaireCollection*,*WindowsSoundRecorder*,*StickyNotes*,*Copilot*,*Windows.Ai*,*BingSearch*'.Split(','); $prov = Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue; foreach($a in $apps){ Write-Host 'Removing' $a; Get-AppxPackage -Name $a -AllUsers | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; if ($prov) { $prov | Where-Object {$_.DisplayName -like $a} | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue } }"" >nul 2>&1

echo.
";
public const string ExpAll = @"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v LaunchTo /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Classes\CLSID\{f874310e-b6b7-47dc-bc84-b9e6b38f5903}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Classes\CLSID\{e88865ea-0e1c-4e20-9aa6-edcd0212c87c}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Classes\CLSID\{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Classes\CLSID\{645FF040-5081-101B-9F08-00AA002F954E}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\HideDesktopIcons\NewStartPanel"" /v ""{645FF040-5081-101B-9F08-00AA002F954E}"" /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v UseCompactMode /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowRecent /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowFrequent /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowCloudFilesInQuickAccess /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v Start_TrackDocs /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32"" /ve /f >nul
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe";
public const string ExpDef = @"reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v LaunchTo /t REG_DWORD /d 2 /f >nul
reg add ""HKCU\Software\Classes\CLSID\{f874310e-b6b7-47dc-bc84-b9e6b38f5903}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Classes\CLSID\{e88865ea-0e1c-4e20-9aa6-edcd0212c87c}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Classes\CLSID\{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Classes\CLSID\{645FF040-5081-101B-9F08-00AA002F954E}"" /v System.IsPinnedToNameSpaceTree /t REG_DWORD /d 0 /f >nul
reg delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\HideDesktopIcons\NewStartPanel"" /v ""{645FF040-5081-101B-9F08-00AA002F954E}"" /f >nul 2>&1
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v UseCompactMode /t REG_DWORD /d 0 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowRecent /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowFrequent /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer"" /v ShowCloudFilesInQuickAccess /t REG_DWORD /d 1 /f >nul
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"" /v Start_TrackDocs /t REG_DWORD /d 1 /f >nul
reg delete ""HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}"" /f >nul 2>&1
taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe";
public const string Restart = @"taskkill /f /im explorer.exe >nul 2>&1
start explorer.exe";
}