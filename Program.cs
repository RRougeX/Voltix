using Voltix.Sensors;
using Voltix.Settings;
using Voltix.UI;

namespace Voltix;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        using var sensorService = new SensorService();
        var settingsService = new SettingsService();
        Application.Run(new TrayApplicationContext(sensorService, settingsService));
    }
}
