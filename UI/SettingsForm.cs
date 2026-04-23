using Voltix.Settings;

namespace Voltix.UI;

internal sealed class SettingsForm : Form
{
    private readonly CheckBox _startWithWindows;
    private readonly CheckBox _showFlyoutOnHover;
    private readonly Label _status;
    private AppSettings _settings;

    public event EventHandler<AppSettings>? SettingsSaved;

    public SettingsForm(AppSettings settings)
    {
        _settings = Clone(settings);

        Text = "Voltix Settings";
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
        Font = Theme.BodyFont;
        Icon = IconFactory.CreateVoltixIcon();
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(470, 285);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(22),
            BackColor = Theme.Background
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        Controls.Add(root);

        root.Controls.Add(new Label
        {
            Text = "Settings",
            Dock = DockStyle.Fill,
            Font = Theme.HeaderFont,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        _startWithWindows = CreateCheckBox("Start with Windows");
        _startWithWindows.Checked = _settings.StartWithWindows;
        root.Controls.Add(_startWithWindows, 0, 1);

        _showFlyoutOnHover = CreateCheckBox("Show flyout on hover");
        _showFlyoutOnHover.Checked = _settings.ShowFlyoutOnHover;
        root.Controls.Add(_showFlyoutOnHover, 0, 2);

        _status = new Label
        {
            Text = $"Sensor refresh: {_settings.RefreshIntervalSeconds} second",
            Dock = DockStyle.Fill,
            Font = Theme.BodyFont,
            ForeColor = Theme.MutedText,
            TextAlign = ContentAlignment.TopLeft
        };
        root.Controls.Add(_status, 0, 3);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Theme.Background
        };
        root.Controls.Add(actions, 0, 4);

        var save = CreateButton("Save");
        save.Click += (_, _) => Save();
        actions.Controls.Add(save);

        var cancel = CreateButton("Cancel");
        cancel.Click += (_, _) => Hide();
        actions.Controls.Add(cancel);

        var shortcut = CreateButton("Desktop Shortcut", 150);
        shortcut.Click += (_, _) => CreateDesktopShortcut();
        actions.Controls.Add(shortcut);
    }

    public void LoadSettings(AppSettings settings)
    {
        _settings = Clone(settings);
        _startWithWindows.Checked = _settings.StartWithWindows;
        _showFlyoutOnHover.Checked = _settings.ShowFlyoutOnHover;
        _status.Text = $"Sensor refresh: {_settings.RefreshIntervalSeconds} second";
    }

    private void Save()
    {
        _settings.StartWithWindows = _startWithWindows.Checked;
        _settings.ShowFlyoutOnHover = _showFlyoutOnHover.Checked;
        _settings.RefreshIntervalSeconds = AppSettings.DefaultRefreshIntervalSeconds;

        try
        {
            StartupManager.SetEnabled(_settings.StartWithWindows);
            SettingsSaved?.Invoke(this, Clone(_settings));
            _status.Text = "Settings saved.";
            Hide();
        }
        catch (Exception ex)
        {
            _status.Text = ex.Message;
        }
    }

    private void CreateDesktopShortcut()
    {
        try
        {
            DesktopShortcutManager.CreateShortcut();
            _status.Text = "Desktop shortcut created.";
        }
        catch (Exception ex)
        {
            _status.Text = ex.Message;
        }
    }

    private static CheckBox CreateCheckBox(string text)
    {
        return new CheckBox
        {
            Text = text,
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            Font = Theme.SectionFont,
            ForeColor = Theme.Text,
            BackColor = Theme.Background,
            Height = 42
        };
    }

    private static Button CreateButton(string text, int width = 94)
    {
        return new Button
        {
            Text = text,
            Width = width,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            Font = Theme.SectionFont,
            ForeColor = Theme.Text,
            BackColor = Theme.SurfaceRaised,
            Margin = new Padding(8, 4, 0, 0)
        };
    }

    private static AppSettings Clone(AppSettings settings)
    {
        return new AppSettings
        {
            StartWithWindows = settings.StartWithWindows,
            ShowFlyoutOnHover = settings.ShowFlyoutOnHover,
            RefreshIntervalSeconds = settings.RefreshIntervalSeconds
        };
    }
}
