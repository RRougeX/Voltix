using System.Drawing.Drawing2D;

namespace Voltix.UI;

internal sealed class GaugeCard : Panel
{
    private readonly GaugeDial _dial;
    private readonly Label _title;
    private readonly Label _subtitle;

    public GaugeCard(string title, Color accent)
    {
        Width = 108;
        Height = 132;
        BackColor = Theme.Surface;
        Margin = new Padding(0, 0, 10, 10);
        Padding = new Padding(8);

        _dial = new GaugeDial
        {
            Width = 88,
            Height = 78,
            Accent = accent,
            Location = new Point(10, 8)
        };
        Controls.Add(_dial);

        _title = new Label
        {
            Text = title,
            Width = 92,
            Height = 22,
            Location = new Point(8, 88),
            Font = Theme.SectionFont,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoEllipsis = true
        };
        Controls.Add(_title);

        _subtitle = new Label
        {
            Text = "n/a",
            Width = 92,
            Height = 18,
            Location = new Point(8, 108),
            Font = Theme.SmallFont,
            ForeColor = Theme.MutedText,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoEllipsis = true
        };
        Controls.Add(_subtitle);
    }

    public void SetReading(SensorDisplayValue value)
    {
        _dial.SetValue(value.Value, value.DisplayValue);
        _subtitle.Text = value.Subtitle;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.Divider, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }

    private sealed class GaugeDial : Control
    {
        public Color Accent { get; set; } = Theme.Accent;
        private float? _value;
        private string _displayValue = "n/a";

        public GaugeDial()
        {
            DoubleBuffered = true;
            BackColor = Theme.Surface;
        }

        public void SetValue(float? value, string displayValue)
        {
            _value = value;
            _displayValue = displayValue;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(9, 7, Width - 18, Width - 18);
            using var basePen = new Pen(Color.FromArgb(60, 66, 78), 7) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var accentPen = new Pen(Accent, 7) { StartCap = LineCap.Round, EndCap = LineCap.Round };

            e.Graphics.DrawArc(basePen, rect, 145, 250);

            if (_value is { } value)
            {
                var sweep = Math.Clamp(value, 0, 100) / 100F * 250F;
                e.Graphics.DrawArc(accentPen, rect, 145, sweep);
            }

            TextRenderer.DrawText(
                e.Graphics,
                _displayValue,
                Theme.ValueFont,
                ClientRectangle,
                Theme.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}

internal readonly record struct SensorDisplayValue(float? Value, string DisplayValue, string Subtitle);
