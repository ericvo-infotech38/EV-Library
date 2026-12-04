using System.Drawing;

namespace EV.Controls.Themes;

public static partial class EVColors
{
    // Light Theme Colors
    public static readonly Color LightBackground = Color.FromArgb(248, 250, 252);
    public static readonly Color LightSurface = Color.FromArgb(255, 255, 255);
    public static readonly Color LightSurfaceAlt = Color.FromArgb(241, 245, 249);
    public static readonly Color LightBorder = Color.FromArgb(203, 213, 225);
    public static readonly Color LightText = Color.FromArgb(15, 23, 42);
    public static readonly Color LightMutedText = Color.FromArgb(100, 116, 139);
    public static readonly Color LightPlaceholder = Color.FromArgb(148, 163, 184);

    // Dark Theme Colors
    public static readonly Color DarkBackground = Color.FromArgb(24, 26, 31);
    public static readonly Color DarkSurface = Color.FromArgb(32, 35, 42);
    public static readonly Color DarkSurfaceAlt = Color.FromArgb(40, 44, 52);
    public static readonly Color DarkBorder = Color.FromArgb(55, 62, 74);
    public static readonly Color DarkText = Color.FromArgb(241, 245, 249);
    public static readonly Color DarkMutedText = Color.FromArgb(148, 163, 184);
    public static readonly Color DarkPlaceholder = Color.FromArgb(113, 128, 150);

    // Accent & Status Colors
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryHover = Color.FromArgb(29, 78, 216);
    public static readonly Color PrimaryPressed = Color.FromArgb(30, 64, 175);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Warning = Color.FromArgb(217, 119, 6);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Error = Color.FromArgb(220, 38, 38);

    // Thanh tiến trình xanh nhạt (Light / Dark)
    public static readonly Color ProgressLightBlueLight = Color.FromArgb(125, 211, 252);
    public static readonly Color ProgressLightBlueDark = Color.FromArgb(56, 189, 248);

    public static readonly Color ProgressTrackLight = Color.FromArgb(226, 232, 240);
    public static readonly Color ProgressTrackDark = Color.FromArgb(42, 46, 55);

    public static readonly Color ProgressBorderLight = Color.FromArgb(148, 163, 184);
    public static readonly Color ProgressBorderDark = Color.FromArgb(71, 85, 105);
}