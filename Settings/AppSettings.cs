namespace Voltix.Settings;

internal sealed class AppSettings
{
    public const int DefaultRefreshIntervalSeconds = 1;

    public bool StartWithWindows { get; set; }
    public bool ShowFlyoutOnHover { get; set; }
    public int RefreshIntervalSeconds { get; set; } = DefaultRefreshIntervalSeconds;
}
