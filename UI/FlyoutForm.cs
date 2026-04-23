using Voltix.Sensors;

namespace Voltix.UI;

internal sealed class FlyoutForm : Form
{
    private Label _timestamp = null!;
    private Label _status = null!;
    private readonly GaugeCard _cpuGauge;
    private readonly GaugeCard _gpuGauge;
    private readonly GaugeCard _powerGauge;
    private readonly SensorSectionView _cpuCores;
    private readonly SensorSectionView _temperatures;
    private readonly SensorSectionView _fans;
    private readonly SensorSectionView _voltages;
    private readonly SensorSectionView _power;

    public event EventHandler? ExitRequested;

    public FlyoutForm()
    {
        Text = "Voltix";
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
        Icon = IconFactory.CreateVoltixIcon();
        Size = new Size(390, 590);
        Padding = new Padding(14);
        DoubleBuffered = true;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Theme.Background
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 148));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        root.Controls.Add(CreateHeader(), 0, 0);

        var gauges = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Theme.Background,
            Padding = new Padding(0, 6, 0, 0)
        };
        _cpuGauge = new GaugeCard("CPU", Theme.Accent);
        _gpuGauge = new GaugeCard("GPU", Color.FromArgb(129, 177, 255));
        _powerGauge = new GaugeCard("Power", Theme.AccentWarm);
        gauges.Controls.Add(_cpuGauge);
        gauges.Controls.Add(_gpuGauge);
        gauges.Controls.Add(_powerGauge);
        root.Controls.Add(gauges, 0, 1);

        var content = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Theme.Background,
            Padding = new Padding(0, 0, 0, 0)
        };
        root.Controls.Add(content, 0, 2);

        _cpuCores = new SensorSectionView("CPU Cores");
        _temperatures = new SensorSectionView("Other Temperatures");
        _fans = new SensorSectionView("Fan Speeds");
        _voltages = new SensorSectionView("Voltages");
        _power = new SensorSectionView("Power Draw");

        content.Controls.Add(_cpuCores);
        content.Controls.Add(_temperatures);
        content.Controls.Add(_fans);
        content.Controls.Add(_voltages);
        content.Controls.Add(_power);

        Deactivate += (_, _) => Hide();
    }

    public void UpdateSnapshot(SensorSnapshot snapshot)
    {
        _timestamp.Text = $"Updated {snapshot.CapturedAt:T}";
        _status.Text = BuildStatus(snapshot);

        _cpuGauge.SetReading(TemperatureGauge(
            snapshot.CpuOverallTemperature,
            string.IsNullOrWhiteSpace(snapshot.CpuTemperatureStatus)
                ? string.IsNullOrWhiteSpace(snapshot.CpuTemperatureSource) ? "overall" : snapshot.CpuTemperatureSource
                : snapshot.CpuTemperatureStatus));
        _gpuGauge.SetReading(TemperatureGauge(snapshot.GpuTemperature, "core"));
        _powerGauge.SetReading(PowerGauge(snapshot.PowerDraws));

        _cpuCores.UpdateReadings(snapshot.CpuCoreTemperatures, "No per-core CPU temperatures reported.");
        _temperatures.UpdateReadings(snapshot.OtherTemperatures, "No extra temperature sensors reported.");
        _fans.UpdateReadings(snapshot.FanSpeeds, "No fan sensors reported.");
        _voltages.UpdateReadings(snapshot.Voltages, "No voltage sensors reported.");
        _power.UpdateReadings(snapshot.PowerDraws, "No power sensors reported.");
    }

    private Control CreateHeader()
    {
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 2,
            BackColor = Theme.Background
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));

        var mark = BrandAssets.CreateLetterLogoView(34, 34);
        mark.Margin = new Padding(0, 1, 8, 0);
        header.Controls.Add(mark, 0, 0);

        var title = new Label
        {
            Text = "Voltix",
            Dock = DockStyle.Fill,
            Font = Theme.HeaderFont,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleLeft
        };
        header.Controls.Add(title, 1, 0);

        var live = new Label
        {
            Text = "LIVE",
            Dock = DockStyle.Fill,
            Font = Theme.SectionFont,
            ForeColor = Theme.Accent,
            TextAlign = ContentAlignment.MiddleRight
        };
        header.Controls.Add(live, 2, 0);

        var exit = new Button
        {
            Text = "X",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            Font = Theme.SectionFont,
            ForeColor = Theme.MutedText,
            BackColor = Theme.Background,
            TabStop = false
        };
        exit.FlatAppearance.BorderSize = 0;
        exit.Click += (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty);
        new ToolTip().SetToolTip(exit, "Exit Voltix");
        header.Controls.Add(exit, 3, 0);

        _timestamp = new Label
        {
            Dock = DockStyle.Fill,
            Font = Theme.SmallFont,
            ForeColor = Theme.MutedText,
            TextAlign = ContentAlignment.MiddleLeft
        };
        header.SetColumnSpan(_timestamp, 2);
        header.Controls.Add(_timestamp, 0, 1);

        _status = new Label
        {
            Dock = DockStyle.Fill,
            Font = Theme.SmallFont,
            ForeColor = Theme.MutedText,
            TextAlign = ContentAlignment.MiddleRight,
            AutoEllipsis = true
        };
        header.SetColumnSpan(_status, 2);
        header.Controls.Add(_status, 2, 1);

        return header;
    }

    private static SensorDisplayValue TemperatureGauge(SensorReading? reading, string subtitle)
    {
        if (reading is null)
        {
            return new SensorDisplayValue(null, "n/a", subtitle);
        }

        return new SensorDisplayValue(
            Math.Clamp(reading.Value, 0, 100),
            $"{reading.Value:F0} C",
            subtitle);
    }

    private static SensorDisplayValue PowerGauge(IReadOnlyList<SensorReading> readings)
    {
        var total = readings.Sum(r => r.Value);
        if (readings.Count == 0 || total <= 0)
        {
            return new SensorDisplayValue(null, "n/a", "watts");
        }

        return new SensorDisplayValue(
            Math.Clamp(total / 350F * 100F, 0, 100),
            $"{total:F0} W",
            readings.Count == 1 ? "sensor" : $"{readings.Count} sensors");
    }

    private static string BuildStatus(SensorSnapshot snapshot)
    {
        if (!snapshot.IsElevated)
        {
            return "not elevated";
        }

        return snapshot.TotalSensorCount == 0
            ? "no sensors"
            : $"{snapshot.TotalSensorCount} sensors";
    }
}
