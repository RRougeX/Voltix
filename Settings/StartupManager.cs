using System.Diagnostics;

namespace Voltix.Settings;

internal static class StartupManager
{
    private const string TaskName = "Voltix";

    public static bool IsEnabled()
    {
        using var process = StartSchtasks($"/Query /TN \"{TaskName}\"");
        return process.WaitForExit(3000) && process.ExitCode == 0;
    }

    public static void SetEnabled(bool enabled)
    {
        if (enabled)
        {
            Enable();
        }
        else
        {
            Disable();
        }
    }

    private static void Enable()
    {
        var exePath = Application.ExecutablePath;
        var command = $"/Create /TN \"{TaskName}\" /SC ONLOGON /RL HIGHEST /TR \"\\\"{exePath}\\\"\" /F";
        using var process = StartSchtasks(command);

        if (!process.WaitForExit(5000) || process.ExitCode != 0)
        {
            throw new InvalidOperationException("Could not create the Voltix startup task.");
        }
    }

    private static void Disable()
    {
        if (!IsEnabled())
        {
            return;
        }

        using var process = StartSchtasks($"/Delete /TN \"{TaskName}\" /F");

        if (!process.WaitForExit(5000) || process.ExitCode != 0)
        {
            throw new InvalidOperationException("Could not remove the Voltix startup task.");
        }
    }

    private static Process StartSchtasks(string arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "schtasks.exe",
            Arguments = arguments,
            CreateNoWindow = true,
            UseShellExecute = false
        };

        return Process.Start(startInfo) ?? throw new InvalidOperationException("Could not start schtasks.exe.");
    }
}
