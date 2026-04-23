using Voltix.Sensors;
using Voltix.Settings;
using Voltix.UI;

namespace Voltix;

internal sealed class TrayApplicationContext : ApplicationContext
{
    private readonly SensorService _sensorService;
    private readonly SettingsService _settingsService;
    private readonly NotifyIcon _notifyIcon;
    private readonly System.Windows.Forms.Timer _refreshTimer;
    private readonly FlyoutForm _flyout;
    private SettingsForm? _settingsForm;
    private DashboardForm? _dashboard;
    private AppSettings _settings;
    private SensorSnapshot _latestSnapshot = SensorSnapshot.Empty;
    private DateTime _lastHoverShow = DateTime.MinValue;

    public TrayApplicationContext(SensorService sensorService, SettingsService settingsService)
    {
        _sensorService = sensorService;
        _settingsService = settingsService;
        _settings = _settingsService.Load();
        _settings.RefreshIntervalSeconds = AppSettings.DefaultRefreshIntervalSeconds;
        _flyout = new FlyoutForm();
        _flyout.ExitRequested += (_, _) => ExitThread();

        _notifyIcon = new NotifyIcon
        {
            Icon = IconFactory.CreateVoltixIcon(),
            Text = "Voltix - Hardware Monitor",
            Visible = true,
            ContextMenuStrip = BuildContextMenu()
        };
        _notifyIcon.MouseClick += OnTrayMouseClick;
        _notifyIcon.MouseMove += (_, _) =>
        {
            if (_settings.ShowFlyoutOnHover && !_flyout.Visible && DateTime.Now - _lastHoverShow > TimeSpan.FromMilliseconds(750))
            {
                _lastHoverShow = DateTime.Now;
                ShowFlyout();
            }
        };

        _refreshTimer = new System.Windows.Forms.Timer { Interval = GetRefreshIntervalMilliseconds() };
        _refreshTimer.Tick += (_, _) => RefreshSensors();
        _refreshTimer.Start();

        RefreshSensors();
    }

    private ContextMenuStrip BuildContextMenu()
    {
        var menu = new ContextMenuStrip
        {
            BackColor = Theme.Surface,
            ForeColor = Theme.Text,
            ShowImageMargin = false
        };

        var openDashboard = new ToolStripMenuItem("Open Dashboard");
        openDashboard.Click += (_, _) => OpenDashboard();

        var settings = new ToolStripMenuItem("Settings");
        settings.Click += (_, _) => OpenSettings();

        var exit = new ToolStripMenuItem("Exit");
        exit.Click += (_, _) => ExitThread();

        menu.Items.Add(openDashboard);
        menu.Items.Add(settings);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(exit);
        return menu;
    }

    private void OnTrayMouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            if (_flyout.Visible)
            {
                _flyout.Hide();
                return;
            }

            ShowFlyout();
        }
    }

    private void OpenDashboard()
    {
        if (_dashboard is null || _dashboard.IsDisposed)
        {
            _dashboard = new DashboardForm();
            _dashboard.FormClosed += (_, _) => _dashboard = null;
        }

        _dashboard.UpdateSnapshot(_latestSnapshot);
        _dashboard.Show();
        _dashboard.WindowState = FormWindowState.Normal;
        _dashboard.Activate();
    }

    private void OpenSettings()
    {
        if (_settingsForm is null || _settingsForm.IsDisposed)
        {
            _settingsForm = new SettingsForm(_settings);
            _settingsForm.SettingsSaved += OnSettingsSaved;
            _settingsForm.FormClosed += (_, _) => _settingsForm = null;
        }
        else
        {
            _settingsForm.LoadSettings(_settings);
        }

        _settingsForm.Show();
        _settingsForm.Activate();
    }

    private void OnSettingsSaved(object? sender, AppSettings settings)
    {
        _settings = settings;
        _settings.RefreshIntervalSeconds = AppSettings.DefaultRefreshIntervalSeconds;
        _settingsService.Save(_settings);
        _refreshTimer.Interval = GetRefreshIntervalMilliseconds();
    }

    private void RefreshSensors()
    {
        _latestSnapshot = _sensorService.GetSnapshot();
        _notifyIcon.Text = BuildTrayText(_latestSnapshot);

        if (_flyout.Visible)
        {
            _flyout.UpdateSnapshot(_latestSnapshot);
        }

        if (_dashboard is { IsDisposed: false })
        {
            _dashboard.UpdateSnapshot(_latestSnapshot);
        }
    }

    private static string BuildTrayText(SensorSnapshot snapshot)
    {
        var cpu = snapshot.CpuOverallTemperature is null
            ? "CPU n/a"
            : $"CPU {snapshot.CpuOverallTemperature.Value:F0}C";
        var gpu = snapshot.GpuTemperature is null
            ? "GPU n/a"
            : $"GPU {snapshot.GpuTemperature.Value:F0}C";

        var text = $"Voltix - {cpu}, {gpu}";
        return text.Length <= 63 ? text : "Voltix - Hardware Monitor";
    }

    private void ShowFlyout()
    {
        _flyout.UpdateSnapshot(_latestSnapshot);
        if (!_flyout.Visible)
        {
            PositionFlyout();
        }

        _flyout.Show();
    }

    private void PositionFlyout()
    {
        var cursor = Cursor.Position;
        var workingArea = Screen.FromPoint(cursor).WorkingArea;
        var x = workingArea.Right - _flyout.Width - 8;
        var y = workingArea.Bottom - _flyout.Height - 8;
        _flyout.Location = new Point(x, Math.Max(y, workingArea.Top + 8));
    }

    private int GetRefreshIntervalMilliseconds()
    {
        return Math.Max(1, _settings.RefreshIntervalSeconds) * 1000;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _refreshTimer.Stop();
            _refreshTimer.Dispose();
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            _flyout.Dispose();
            _dashboard?.Dispose();
            _settingsForm?.Dispose();
        }

        base.Dispose(disposing);
    }
}
