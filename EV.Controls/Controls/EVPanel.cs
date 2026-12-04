using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EV.Controls.Controls;

[Designer("System.Windows.Forms.Design.ParentControlDesigner, System.Design")]
public class EVPanel : Panel
{
    private EVControlSize _controlSize = EVControlSize.Medium;
    private EVThemeMode _themeMode = EVThemeMode.Light;
    private int _borderRadius = 10;
    private int _borderThickness = 1;

    // Color.Empty = tự dùng màu chuẩn theo ThemeMode + EVColors
    private Color _fillColor = Color.Empty;
    private Color _textColor = Color.Empty;
    private Color _borderColor = Color.Empty;

    public EVPanel()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        BackColor = Color.Transparent;
        Size = new Size(320, 180);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        ApplyDefaultPadding();
    }

    // =========================
    // APPEARANCE
    // =========================

    [Category("EV Appearance")]
    [Description("Mức độ padding mặc định theo kích thước (Small, Medium, Large).")]
    [DefaultValue(EVControlSize.Medium)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVControlSize ControlSize
    {
        get => _controlSize;
        set
        {
            _controlSize = value;
            ApplyDefaultPadding();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Chế độ giao diện sáng (Light) hoặc tối (Dark).")]
    [DefaultValue(EVThemeMode.Light)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVThemeMode ThemeMode
    {
        get => _themeMode;
        set
        {
            _themeMode = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Độ bo góc của panel.")]
    [DefaultValue(10)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int BorderRadius
    {
        get => _borderRadius;
        set
        {
            _borderRadius = Math.Max(0, value);
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Độ dày viền panel (0 để ẩn viền).")]
    [DefaultValue(1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int BorderThickness
    {
        get => _borderThickness;
        set
        {
            _borderThickness = Math.Clamp(value, 0, 8);
            Invalidate();
        }
    }

    // =========================
    // CUSTOM COLORS (EMPTY = AUTO THEME)
    // =========================

    [Category("EV Colors")]
    [Description("Màu nền panel. Để trống (Empty) để tự dùng màu chuẩn theo ThemeMode.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            Invalidate();
        }
    }

    [Category("EV Colors")]
    [Description("Màu chữ mặc định cho các control bên trong. Để trống (Empty) để tự dùng màu chuẩn theo ThemeMode.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color TextColor
    {
        get => _textColor;
        set
        {
            _textColor = value;
            Invalidate();
        }
    }

    [Category("EV Colors")]
    [Description("Màu viền panel. Để trống (Empty) để tự dùng màu chuẩn theo ThemeMode.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            _borderColor = value;
            Invalidate();
        }
    }

    // =========================
    // HELPERS & PAINT
    // =========================

    private void ApplyDefaultPadding()
    {
        int pad = _controlSize switch
        {
            EVControlSize.Small => 10,
            EVControlSize.Medium => 16,
            EVControlSize.Large => 24,
            _ => 16
        };

        Padding = new Padding(pad);
    }

    private (Color fill, Color border, Color fore) ResolveColors()
    {
        bool dark = _themeMode == EVThemeMode.Dark;

        Color defaultFill = dark ? EVColors.DarkBackground : EVColors.LightBackground;
        Color defaultBorder = dark ? EVColors.DarkBorder : EVColors.LightBorder;
        Color defaultFore = dark ? EVColors.DarkText : EVColors.LightText;

        Color fill = _fillColor.IsEmpty ? defaultFill : _fillColor;
        Color border = _borderColor.IsEmpty ? defaultBorder : _borderColor;
        Color fore = _textColor.IsEmpty ? defaultFore : _textColor;

        return (fill, border, fore);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        (Color fillColor, Color borderColor, Color foreColor) = ResolveColors();
        ForeColor = foreColor;

        Rectangle rect = new Rectangle(
            0,
            0,
            Math.Max(1, Width - 1),
            Math.Max(1, Height - 1));

        using GraphicsPath path = CreateRoundedPath(rect, _borderRadius);

        using SolidBrush fillBrush = new SolidBrush(fillColor);
        e.Graphics.FillPath(fillBrush, path);

        if (_borderThickness > 0)
        {
            float inset = _borderThickness / 2F;
            RectangleF borderRect = new RectangleF(
                inset,
                inset,
                Math.Max(1F, Width - 1F - _borderThickness),
                Math.Max(1F, Height - 1F - _borderThickness));

            using GraphicsPath borderPath = CreateRoundedPath(borderRect, Math.Max(0, _borderRadius - _borderThickness / 2));
            using Pen borderPen = new Pen(borderColor, _borderThickness);
            e.Graphics.DrawPath(borderPen, borderPath);
        }
    }

    private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
    {
        return CreateRoundedPath(
            new RectangleF(rect.X, rect.Y, rect.Width, rect.Height),
            radius);
    }

    private static GraphicsPath CreateRoundedPath(RectangleF rect, int radius)
    {
        GraphicsPath path = new GraphicsPath();
        float diameter = Math.Min(radius * 2F, Math.Min(rect.Width, rect.Height));
        if (diameter <= 0F || rect.Width <= 0F || rect.Height <= 0F)
        {
            path.AddRectangle(rect);
            return path;
        }

        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}