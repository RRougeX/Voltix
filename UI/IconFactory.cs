namespace Voltix.UI;

internal static class IconFactory
{
    public static Icon CreateVoltixIcon()
    {
        var logo = BrandAssets.TryLoadLetterLogo();
        if (logo is not null)
        {
            using (logo)
            {
                return CreateIconFromImage(logo);
            }
        }

        using var bitmap = new Bitmap(32, 32);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        graphics.Clear(Color.Transparent);

        using var background = new SolidBrush(Color.FromArgb(24, 26, 32));
        using var accent = new SolidBrush(Theme.Accent);
        using var warm = new SolidBrush(Theme.AccentWarm);
        graphics.FillEllipse(background, 1, 1, 30, 30);

        var bolt = new[]
        {
            new Point(18, 4),
            new Point(8, 17),
            new Point(15, 17),
            new Point(12, 28),
            new Point(24, 13),
            new Point(17, 13)
        };

        graphics.FillPolygon(warm, bolt);
        graphics.FillEllipse(accent, 21, 21, 5, 5);

        return CreateIconFromImage(bitmap);
    }

    private static Icon CreateIconFromImage(Image image)
    {
        using var bitmap = new Bitmap(32, 32);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        graphics.Clear(Color.Transparent);
        graphics.DrawImage(image, GetCenteredFitRectangle(image.Size, new Size(32, 32)));

        var handle = bitmap.GetHicon();
        try
        {
            using var icon = Icon.FromHandle(handle);
            return (Icon)icon.Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    private static Rectangle GetCenteredFitRectangle(Size imageSize, Size bounds)
    {
        if (imageSize.Width <= 0 || imageSize.Height <= 0)
        {
            return new Rectangle(Point.Empty, bounds);
        }

        var scale = Math.Min((float)bounds.Width / imageSize.Width, (float)bounds.Height / imageSize.Height);
        var width = Math.Max(1, (int)Math.Round(imageSize.Width * scale));
        var height = Math.Max(1, (int)Math.Round(imageSize.Height * scale));
        var x = (bounds.Width - width) / 2;
        var y = (bounds.Height - height) / 2;
        return new Rectangle(x, y, width, height);
    }

    [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr hIcon);
}
