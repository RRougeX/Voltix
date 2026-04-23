namespace Voltix.UI;

internal static class Theme
{
    public static readonly Color Background = Color.FromArgb(18, 20, 24);
    public static readonly Color Surface = Color.FromArgb(28, 31, 37);
    public static readonly Color SurfaceRaised = Color.FromArgb(38, 42, 50);
    public static readonly Color Accent = Color.FromArgb(118, 225, 196);
    public static readonly Color AccentWarm = Color.FromArgb(255, 196, 97);
    public static readonly Color Text = Color.FromArgb(240, 244, 248);
    public static readonly Color MutedText = Color.FromArgb(151, 160, 173);
    public static readonly Color Divider = Color.FromArgb(58, 64, 76);

    public static readonly Font HeaderFont = new("Segoe UI Semibold", 18F, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font SectionFont = new("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font BodyFont = new("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font ValueFont = new("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point);
    public static readonly Font SmallFont = new("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
}
