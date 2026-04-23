using System.Reflection;

namespace Voltix.UI;

internal static class BrandAssets
{
    public const string FullLogoFileName = "voltix.png";
    public const string LetterLogoFileName = "voltixletter.png";

    public static Image? TryLoadFullLogo()
    {
        return TryLoadImage(FullLogoFileName);
    }

    public static Image? TryLoadLetterLogo()
    {
        return TryLoadImage(LetterLogoFileName);
    }

    public static Control CreateFullLogoView(int width, int height, string fallbackText)
    {
        var logo = TryLoadFullLogo();
        if (logo is null)
        {
            return new Label
            {
                Text = fallbackText,
                Width = width,
                Height = height,
                Font = Theme.HeaderFont,
                ForeColor = Theme.Text,
                BackColor = Theme.Background,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        return new PictureBox
        {
            Image = logo,
            Width = width,
            Height = height,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Theme.Background,
            Margin = new Padding(0)
        };
    }

    public static Control CreateLetterLogoView(int width, int height)
    {
        var logo = TryLoadLetterLogo();
        if (logo is null)
        {
            return new Label
            {
                Text = "V",
                Width = width,
                Height = height,
                Font = Theme.HeaderFont,
                ForeColor = Theme.Accent,
                BackColor = Theme.Background,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        return new PictureBox
        {
            Image = logo,
            Width = width,
            Height = height,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Theme.Background,
            Margin = new Padding(0)
        };
    }

    private static Image? TryLoadImage(string fileName)
    {
        var resourceName = $"Voltix.Assets.{fileName}";
        var assembly = Assembly.GetExecutingAssembly();
        using var resourceStream = assembly.GetManifestResourceStream(resourceName);
        if (resourceStream is not null)
        {
            using var resourceImage = Image.FromStream(resourceStream);
            return new Bitmap(resourceImage);
        }

        var path = Path.Combine(AppContext.BaseDirectory, "Assets", fileName);

        if (!File.Exists(path))
        {
            path = Path.Combine(Application.StartupPath, "Assets", fileName);
        }

        if (!File.Exists(path))
        {
            return null;
        }

        using var stream = File.OpenRead(path);
        using var image = Image.FromStream(stream);
        return new Bitmap(image);
    }
}
