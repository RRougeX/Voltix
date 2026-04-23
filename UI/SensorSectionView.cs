using Voltix.Sensors;

namespace Voltix.UI;

internal sealed class SensorSectionView : Panel
{
    private readonly Label _title;
    private readonly Label _empty;
    private readonly TableLayoutPanel _rows;
    private readonly Dictionary<string, Label> _valueLabels = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Control> _rowControls = new(StringComparer.OrdinalIgnoreCase);

    public SensorSectionView(string title)
    {
        Width = 344;
        AutoSize = true;
        BackColor = Theme.Surface;
        Padding = new Padding(12, 10, 12, 10);
        Margin = new Padding(0, 0, 0, 10);

        _title = new Label
        {
            Text = title,
            Width = 318,
            Height = 24,
            Location = new Point(12, 10),
            Font = Theme.SectionFont,
            ForeColor = Theme.Accent,
            TextAlign = ContentAlignment.MiddleLeft
        };
        Controls.Add(_title);

        _empty = new Label
        {
            Width = 318,
            Height = 28,
            Location = new Point(12, 38),
            Font = Theme.BodyFont,
            ForeColor = Theme.MutedText,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        Controls.Add(_empty);

        _rows = new TableLayoutPanel
        {
            Width = 318,
            AutoSize = true,
            ColumnCount = 1,
            Location = new Point(12, 38),
            BackColor = Theme.Surface
        };
        Controls.Add(_rows);
    }

    public void UpdateReadings(IReadOnlyList<SensorReading> readings, string emptyText, int limit = 8)
    {
        var visibleReadings = readings.Take(limit).ToList();
        _empty.Text = readings.Count > 0 ? string.Empty : emptyText;
        _empty.Visible = readings.Count == 0;
        _rows.Visible = readings.Count > 0;

        var liveNames = new HashSet<string>(visibleReadings.Select(r => r.Name), StringComparer.OrdinalIgnoreCase);
        foreach (var staleName in _rowControls.Keys.Where(name => !liveNames.Contains(name)).ToList())
        {
            _rows.Controls.Remove(_rowControls[staleName]);
            _rowControls[staleName].Dispose();
            _rowControls.Remove(staleName);
            _valueLabels.Remove(staleName);
        }

        foreach (var reading in visibleReadings)
        {
            if (!_valueLabels.TryGetValue(reading.Name, out var valueLabel))
            {
                var row = CreateRow(reading.Name, out valueLabel);
                _rowControls[reading.Name] = row;
                _valueLabels[reading.Name] = valueLabel;
                _rows.Controls.Add(row);
            }

            valueLabel.Text = Format(reading);
        }

        Height = Math.Max(74, 58 + Math.Max(1, visibleReadings.Count) * 26);
    }

    private static Control CreateRow(string name, out Label valueLabel)
    {
        var row = new TableLayoutPanel
        {
            Width = 318,
            Height = 26,
            ColumnCount = 2,
            BackColor = Theme.Surface,
            Margin = new Padding(0)
        };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

        row.Controls.Add(new Label
        {
            Text = name,
            Dock = DockStyle.Fill,
            Font = Theme.BodyFont,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        }, 0, 0);

        valueLabel = new Label
        {
            Dock = DockStyle.Fill,
            Font = Theme.ValueFont,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleRight,
            AutoEllipsis = true
        };
        row.Controls.Add(valueLabel, 1, 0);

        return row;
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
}
