using Voltix.Sensors;

namespace Voltix.UI;

internal sealed class DashboardForm : Form
{
    private readonly FlowLayoutPanel _content;
    private readonly Label _subtitle;
    private readonly GaugeCard _cpuGauge;
    private readonly GaugeCard _gpuGauge;
    private readonly GaugeCard _powerGauge;
    private SensorSnapshot _latestSnapshot = SensorSnapshot.Empty;

    public DashboardForm()
    {
        Text = "Voltix Dashboard";
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
        Font = Theme.BodyFont;
        Icon = IconFactory.CreateVoltixIcon();
        MinimumSize = new Size(760, 560);
        StartPosition = FormStartPosition.CenterScreen;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(22),
            BackColor = Theme.Background
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 148));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Theme.Background
        };
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        root.Controls.Add(header, 0, 0);

        var titlePanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Theme.Background
        };
        titlePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
        titlePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        titlePanel.Controls.Add(BrandAssets.CreateLetterLogoView(34, 34), 0, 0);
        titlePanel.Controls.Add(new Label
        {
            Text = "Voltix Dashboard",
            Dock = DockStyle.Fill,
            Font = Theme.HeaderFont,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleLeft
        }, 1, 0);
        header.Controls.Add(titlePanel, 0, 0);

        _subtitle = new Label
        {
            Dock = DockStyle.Fill,
            Font = Theme.BodyFont,
            ForeColor = Theme.MutedText,
            TextAlign = ContentAlignment.MiddleLeft
        };
        header.Controls.Add(_subtitle, 0, 1);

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

        _content = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Theme.Background,
            Padding = new Padding(0, 6, 0, 0)
        };
        root.Controls.Add(_content, 0, 2);
    }

    public void UpdateSnapshot(SensorSnapshot snapshot)
    {
        _subtitle.Text = $"Sensor data refreshes every second. Last updated {snapshot.CapturedAt:T}.";
        _cpuGauge.SetReading(TemperatureGauge(
            snapshot.CpuOverallTemperature,
            string.IsNullOrWhiteSpace(snapshot.CpuTemperatureStatus)
                ? string.IsNullOrWhiteSpace(snapshot.CpuTemperatureSource) ? "overall" : snapshot.CpuTemperatureSource
                : snapshot.CpuTemperatureStatus));
        _gpuGauge.SetReading(TemperatureGauge(snapshot.GpuTemperature, "core"));
        _powerGauge.SetReading(PowerGauge(snapshot.PowerDraws));

        _content.SuspendLayout();
        _content.Controls.Clear();

        AddSection("Temperature Summary", new[]
        {
            SnapshotReading(GetCpuSummaryName(snapshot), snapshot.CpuOverallTemperature),
            SnapshotReading("GPU", snapshot.GpuTemperature)
        }.Where(r => r is not null).Cast<SensorReading>().ToList(), "No CPU or GPU temperature sensors reported.");

        AddSection("CPU Core Temperatures", snapshot.CpuCoreTemperatures, "No per-core CPU temperatures reported.");
        AddSection("Other Temperatures", snapshot.OtherTemperatures, "No extra temperature sensors reported.");
        AddSection("Voltages", snapshot.Voltages, "No voltage sensors reported.");
        AddSection("Fan Speeds", snapshot.FanSpeeds, "No fan sensors reported.");
        AddSection("Power Draw", snapshot.PowerDraws, "No power sensors reported.");

        _content.ResumeLayout();
        _latestSnapshot = snapshot;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        if (MainMenuStrip is not null)
        {
            return;
        }

        var menu = new MenuStrip
        {
            BackColor = Theme.Surface,
            ForeColor = Theme.Text
        };
        var tools = new ToolStripMenuItem("Tools");
        var export = new ToolStripMenuItem("Export Sensor Debug");
        export.Click += (_, _) => ExportSensorDebug();
        tools.DropDownItems.Add(export);
        menu.Items.Add(tools);
        MainMenuStrip = menu;
        Controls.Add(menu);
    }

    private void ExportSensorDebug()
    {
        var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        var path = Path.Combine(desktop, "voltix-sensors.txt");
        File.WriteAllLines(path, _latestSnapshot.DebugSensors);
        MessageBox.Show(this, $"Sensor list saved to:{Environment.NewLine}{path}", "Voltix", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void AddSection(string title, IReadOnlyList<SensorReading> readings, string emptyText)
    {
        var panel = new TableLayoutPanel
        {
            Width = 330,
            AutoSize = true,
            ColumnCount = 1,
            BackColor = Theme.Surface,
            Padding = new Padding(14),
            Margin = new Padding(0, 0, 14, 14)
        };

        panel.Controls.Add(new Label
        {
            Text = title,
            Width = 292,
            Height = 28,
            Font = Theme.SectionFont,
            ForeColor = Theme.Accent,
            TextAlign = ContentAlignment.MiddleLeft
        });

        if (readings.Count == 0)
        {
            panel.Controls.Add(new Label
            {
                Text = emptyText,
                Width = 292,
                Height = 30,
                Font = Theme.BodyFont,
                ForeColor = Theme.MutedText,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            });
        }
        else
        {
            foreach (var reading in readings)
            {
                panel.Controls.Add(CreateRow(reading));
            }
        }

        _content.Controls.Add(panel);
    }

    private static Control CreateRow(SensorReading reading)
    {
        var row = new TableLayoutPanel
        {
            Width = 292,
            Height = 27,
            ColumnCount = 2,
            BackColor = Theme.Surface,
            Margin = new Padding(0, 0, 0, 1)
        };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));

        row.Controls.Add(new Label
        {
            Text = reading.Name,
            Dock = DockStyle.Fill,
            Font = Theme.BodyFont,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 0);

        row.Controls.Add(new Label
        {
            Text = Format(reading),
            Dock = DockStyle.Fill,
            Font = Theme.ValueFont,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleRight,
            AutoEllipsis = true
        }, 1, 0);

        return row;
    }

    private static SensorReading? SnapshotReading(string name, SensorReading? reading)
    {
        return reading is null ? null : reading with { Name = name };
    }

    private static string GetCpuSummaryName(SensorSnapshot snapshot)
    {
        if (!string.IsNullOrWhiteSpace(snapshot.CpuTemperatureSource))
        {
            return $"CPU Overall ({snapshot.CpuTemperatureSource})";
        }

        return string.IsNullOrWhiteSpace(snapshot.CpuTemperatureStatus)
            ? "CPU Overall"
            : $"CPU Overall ({snapshot.CpuTemperatureStatus})";
    }

    private static string Format(SensorReading reading)
    {
        return reading.Unit switch
        {
            "RPM" => $"{reading.Value:N0} {reading.Unit}",
            "V" => $"{reading.Value:N2} {reading.Unit}",
            _ => $"{reading.Value:N1} {reading.Unit}"
        };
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
}
