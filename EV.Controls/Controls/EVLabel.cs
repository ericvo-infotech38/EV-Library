using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Windows.Forms;

namespace EV.Controls.Controls;

public enum EVLabelStyle
{
    Body,
    Title,
    Subtitle,
    Caption
}

public class EVLabel : Label
{
    private EVThemeMode _themeMode = EVThemeMode.Light;
    private EVLabelStyle _labelStyle = EVLabelStyle.Body;
    private Color _textColor = Color.Empty;

    public EVLabel()
    {
        SetStyle(
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        BackColor = Color.Transparent;
        ApplyStyleFont();
        ApplyThemeVisuals();
    }

    [Category("EV Appearance")]
    [Description("Chế độ giao diện (Light, Dark, System).")]
    [DefaultValue(EVThemeMode.Light)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVThemeMode ThemeMode
    {
        get => _themeMode;
        set
        {
            if (_themeMode == value)
                return;

            _themeMode = value;
            ApplyThemeVisuals();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Kiểu phân cấp chữ mặc định (Body, Title, Subtitle, Caption).")]
    [DefaultValue(EVLabelStyle.Body)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVLabelStyle LabelStyle
    {
        get => _labelStyle;
        set
        {
            if (_labelStyle == value)
                return;

            _labelStyle = value;
            ApplyStyleFont();
            Invalidate();
        }
    }

    [Category("EV Colors")]
    [Description("Màu chữ tùy chỉnh. Để trống (Empty) để tự dùng theo ThemeMode.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TextColor
    {
        get => _textColor;
        set
        {
            _textColor = value;
            ApplyThemeVisuals();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Browsable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [AllowNull]
    public override string Text
    {
        get => base.Text;
        set
        {
            base.Text = value ?? string.Empty;
            Invalidate();
        }
    }

    protected override void OnParentChanged(EventArgs e)
    {
        base.OnParentChanged(e);
        if (Parent is EVForm evForm)
        {
            _themeMode = evForm.ThemeMode;
            ApplyThemeVisuals();
            Invalidate();
        }
        else if (Parent is EVPanel evPanel)
        {
            _themeMode = evPanel.ThemeMode;
            ApplyThemeVisuals();
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (!string.IsNullOrEmpty(Text))
        {
            TextFormatFlags flags = ConvertToTextFormatFlags(TextAlign) | TextFormatFlags.ExpandTabs;
            if (!UseMnemonic)
                flags |= TextFormatFlags.NoPrefix;

            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor, flags);
        }
    }

    private void ApplyStyleFont()
    {
        Font = _labelStyle switch
        {
            EVLabelStyle.Title => new Font("Segoe UI", 14F, FontStyle.Bold),
            EVLabelStyle.Subtitle => new Font("Segoe UI", 10.5F, FontStyle.Bold),
            EVLabelStyle.Caption => new Font("Segoe UI", 8.5F, FontStyle.Regular),
            _ => new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };
    }

    private bool IsDarkThemeActive()
    {
        if (_themeMode == EVThemeMode.Dark)
            return true;

        if (_themeMode == EVThemeMode.Light)
            return false;

        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            if (key?.GetValue("AppsUseLightTheme") is int v)
                return v == 0;
        }
        catch
        {
            // Bỏ qua nếu không đọc được registry
        }

        return false;
    }

    private void ApplyThemeVisuals()
    {
        BackColor = Color.Transparent;

        if (!_textColor.IsEmpty)
        {
            ForeColor = _textColor;
            return;
        }

        bool dark = IsDarkThemeActive();
        ForeColor = _labelStyle == EVLabelStyle.Caption
            ? (dark ? Color.FromArgb(161, 161, 170) : Color.FromArgb(100, 116, 139))
            : (dark ? EVColors.DarkText : EVColors.LightText);
    }

    private static TextFormatFlags ConvertToTextFormatFlags(ContentAlignment align)
    {
        TextFormatFlags flags = TextFormatFlags.WordBreak;

        flags |= align switch
        {
            ContentAlignment.TopLeft or ContentAlignment.MiddleLeft or ContentAlignment.BottomLeft => TextFormatFlags.Left,
            ContentAlignment.TopCenter or ContentAlignment.MiddleCenter or ContentAlignment.BottomCenter => TextFormatFlags.HorizontalCenter,
            ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight => TextFormatFlags.Right,
            _ => TextFormatFlags.Left
        };

        flags |= align switch
        {
            ContentAlignment.TopLeft or ContentAlignment.TopCenter or ContentAlignment.TopRight => TextFormatFlags.Top,
            ContentAlignment.MiddleLeft or ContentAlignment.MiddleCenter or ContentAlignment.MiddleRight => TextFormatFlags.VerticalCenter,
            ContentAlignment.BottomLeft or ContentAlignment.BottomCenter or ContentAlignment.BottomRight => TextFormatFlags.Bottom,
            _ => TextFormatFlags.Top
        };

        return flags;
    }
}