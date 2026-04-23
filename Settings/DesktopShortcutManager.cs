namespace Voltix.Settings;

internal static class DesktopShortcutManager
{
    public static void CreateShortcut()
    {
        var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        var shortcutPath = Path.Combine(desktop, "Voltix.lnk");
        var targetPath = Application.ExecutablePath;

        var shellType = Type.GetTypeFromProgID("WScript.Shell")
            ?? throw new InvalidOperationException("Windows Script Host is not available.");
        dynamic shell = Activator.CreateInstance(shellType)
            ?? throw new InvalidOperationException("Could not create Windows shortcut service.");
        dynamic shortcut = shell.CreateShortcut(shortcutPath);

        shortcut.TargetPath = targetPath;
        shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath) ?? AppContext.BaseDirectory;
        shortcut.Description = "Voltix hardware monitor";
        shortcut.IconLocation = targetPath;
        shortcut.Save();
    }
}
