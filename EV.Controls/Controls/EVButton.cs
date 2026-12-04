using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace EV.Controls.Controls;

[DefaultEvent(nameof(Click))]
public class EVButton : UserControl
{
    private EVButtonVariant _variant = EVButtonVariant.Primary;
    private EVButtonShape _shape = EVButtonShape.Rounded;
    private EVControlSize _buttonSize = EVControlSize.Medium;
    private EVThemeMode _themeMode = EVThemeMode.Light;
    private ContentAlignment _textAlign = ContentAlignment.MiddleCenter;
    private Point _textOffset = Point.Empty;
    private int _borderRadius = 8;

    // Color.Empty = tự dùng màu chuẩn theo Variant + ThemeMode + EVColors
    private Color _fillColor = Color.Empty;
    private Color _textColor = Color.Empty;
    private Color _borderColor = Color.Empty;

    private bool _isHovered;
    private bool _isPressed;
    private bool _isAdjustingSize;

    public EVButton()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        Size = new Size(120, 40);
        MinimumSize = new Size(28, 28);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;

        Font = new Font(
            new FontFamily("Segoe UI"),
            10F,
            FontStyle.Bold);

        ApplyShapeLayout();
    }

    // =========================
    // APPEARANCE
    // =========================

    [Category("EV Appearance")]
    [Description("Nội dung chữ hiển thị trên nút.")]
    [Browsable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override string Text
    {
        get => base.Text;
        set
        {
            base.Text = value ?? string.Empty;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Căn chỉnh vị trí chữ bên trong nút (mặc định căn giữa).")]
    [DefaultValue(ContentAlignment.MiddleCenter)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public ContentAlignment TextAlign
    {
        get => _textAlign;
        set
        {
            _textAlign = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Dịch chuyển vị trí chữ thêm theo trục X và Y (pixel).")]
    [DefaultValue(typeof(Point), "0, 0")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Point TextOffset
    {
        get => _textOffset;
        set
        {
            _textOffset = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Kiểu hiển thị của nút.")]
    [DefaultValue(EVButtonVariant.Primary)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVButtonVariant Variant
    {
        get => _variant;
        set
        {
            _variant = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Hình dạng nút: Rounded (bo góc), Circle (hình tròn), Pill (bo tròn 2 đầu).")]
    [DefaultValue(EVButtonShape.Rounded)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVButtonShape Shape
    {
        get => _shape;
        set
        {
            _shape = value;
            ApplyShapeLayout();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Kích thước chiều cao đồng bộ với EVTextBox (Small: 32, Medium: 40, Large: 44).")]
    [DefaultValue(EVControlSize.Medium)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVControlSize ButtonSize
    {
        get => _buttonSize;
        set
        {
            _buttonSize = value;
            if (_shape != EVButtonShape.Circle)
            {
                Height = GetButtonHeight();
            }
            UpdateFontForSize();
            ApplyShapeLayout();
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
    [Description("Độ bo tròn 4 góc của nút khi Shape = Rounded.")]
    [DefaultValue(8)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int BorderRadius
    {
        get => _borderRadius;
        set
        {
            _borderRadius = Math.Max(0, value);
            UpdateRegion();
            Invalidate();
        }
    }

    // =========================
    // CUSTOM COLORS (EMPTY = AUTO THEME)
    // =========================

    [Category("EV Colors")]
    [Description("Màu nền nút. Để trống (Empty) để tự dùng màu chuẩn theo Variant và ThemeMode.")]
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
    [Description("Màu chữ trên nút. Để trống (Empty) để tự dùng màu chuẩn theo Variant và ThemeMode.")]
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
    [Description("Màu viền nút. Để trống (Empty) để tự dùng màu chuẩn theo Variant và ThemeMode.")]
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
    // LAYOUT & INTERACTION
    // =========================

    private int GetButtonHeight() => _buttonSize switch
    {
        EVControlSize.Small => 32,
        EVControlSize.Medium => 40,
        EVControlSize.Large => 44,
        _ => 40
    };

    private float GetFontSize() => _buttonSize == EVControlSize.Small ? 9F : 10F;

    private void UpdateFontForSize()
    {
        float targetSize = GetFontSize();
        if (Math.Abs(Font.Size - targetSize) > 0.01F)
        {
            Font oldFont = Font;
            Font = new Font(
                new FontFamily("Segoe UI"),
                targetSize,
                FontStyle.Bold);
            oldFont.Dispose();
        }
    }

    private void ApplyShapeLayout()
    {
        if (_isAdjustingSize)
            return;

        if (_shape == EVButtonShape.Circle)
        {
            int diameter = Math.Max(28, Math.Min(Width, Height));
            if (Width != diameter || Height != diameter)
            {
                _isAdjustingSize = true;
                try
                {
                    Size = new Size(diameter, diameter);
                }
                finally
                {
                    _isAdjustingSize = false;
                }
            }
        }

        UpdateRegion();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        ApplyShapeLayout();
    }

    private void UpdateRegion()
    {
        Rectangle rect = new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height));
        using GraphicsPath path = CreateShapePath(rect);
        Region? oldRegion = Region;
        Region = new Region(path);
        oldRegion?.Dispose();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (!Enabled) return;
        _isHovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _isHovered = false;
        _isPressed = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (Enabled && e.Button == MouseButtons.Left)
        {
            _isPressed = true;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _isPressed = false;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Region?.Dispose();
        }
        base.Dispose(disposing);
    }

    // =========================
    // PAINT
    // =========================

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Rectangle drawRect = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        using GraphicsPath path = CreateShapePath(drawRect);

        (Color fillColor, Color textColor, Color borderColor, float borderWidth) = ResolveColors();

        if (Enabled)
        {
            if (_isPressed)
            {
                fillColor = fillColor == Color.Transparent
                    ? (_themeMode == EVThemeMode.Dark ? EVColors.DarkBorder : Color.FromArgb(219, 234, 254))
                    : ControlPaint.Dark(fillColor, 0.12F);
            }
            else if (_isHovered)
            {
                if (fillColor == Color.Transparent)
                {
                    fillColor = _themeMode == EVThemeMode.Dark
                        ? EVColors.DarkBackground
                        : Color.FromArgb(239, 246, 255);
                }
                else
                {
                    fillColor = ControlPaint.Light(fillColor, 0.08F);
                }
            }
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        if (fillColor != Color.Transparent)
        {
            using SolidBrush bgBrush = new SolidBrush(fillColor);
            e.Graphics.FillPath(bgBrush, path);
        }

        if (borderWidth > 0 && borderColor != Color.Transparent)
        {
            using Pen borderPen = new Pen(borderColor, borderWidth);
            e.Graphics.DrawPath(borderPen, path);
        }

        Rectangle textRect = GetTextBounds(drawRect);

        TextFormatFlags flags = ConvertToTextFormatFlags(_textAlign);
        if (_shape != EVButtonShape.Circle)
        {
            flags |= TextFormatFlags.EndEllipsis;
        }

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            textRect,
            textColor,
            flags);
    }

    private Rectangle GetTextBounds(Rectangle drawRect)
    {
        if (_shape == EVButtonShape.Circle)
        {
            int diameter = Math.Min(drawRect.Width, drawRect.Height);
            Rectangle circleRect = new Rectangle(
                drawRect.X + (drawRect.Width - diameter) / 2,
                drawRect.Y + (drawRect.Height - diameter) / 2,
                diameter,
                diameter);

            return new Rectangle(
                circleRect.X + _textOffset.X,
                circleRect.Y + _textOffset.Y,
                Math.Max(1, circleRect.Width),
                Math.Max(1, circleRect.Height));
        }

        return new Rectangle(
            drawRect.X + Padding.Left + _textOffset.X,
            drawRect.Y + Padding.Top + _textOffset.Y,
            Math.Max(1, drawRect.Width - Padding.Horizontal),
            Math.Max(1, drawRect.Height - Padding.Vertical));
    }

    private static TextFormatFlags ConvertToTextFormatFlags(ContentAlignment align)
    {
        TextFormatFlags horizontal = align switch
        {
            ContentAlignment.TopLeft or ContentAlignment.MiddleLeft or ContentAlignment.BottomLeft
                => TextFormatFlags.Left,
            ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight
                => TextFormatFlags.Right,
            _ => TextFormatFlags.HorizontalCenter
        };

        TextFormatFlags vertical = align switch
        {
            ContentAlignment.TopLeft or ContentAlignment.TopCenter or ContentAlignment.TopRight
                => TextFormatFlags.Top,
            ContentAlignment.BottomLeft or ContentAlignment.BottomCenter or ContentAlignment.BottomRight
                => TextFormatFlags.Bottom,
            _ => TextFormatFlags.VerticalCenter
        };

        return horizontal | vertical;
    }

    private (Color fill, Color text, Color border, float borderWidth) ResolveColors()
    {
        bool dark = _themeMode == EVThemeMode.Dark;

        (Color defaultFill, Color defaultText, Color defaultBorder, float defaultBorderWidth) = _variant switch
        {
            EVButtonVariant.Secondary => (
                dark ? EVColors.DarkBackground : Color.FromArgb(243, 244, 246),
                dark ? EVColors.DarkText : EVColors.LightText,
                dark ? EVColors.DarkBorder : EVColors.LightBorder,
                1F),
            EVButtonVariant.Outline => (
                Color.Transparent,
                dark ? EVColors.DarkText : EVColors.Primary,
                dark ? EVColors.DarkBorder : EVColors.Primary,
                1.2F),
            EVButtonVariant.Danger => (
                EVColors.Error,
                Color.White,
                EVColors.Error,
                0F),
            _ => (
                EVColors.Primary,
                Color.White,
                EVColors.Primary,
                0F)
        };

        Color resolvedFill = _fillColor.IsEmpty ? defaultFill : _fillColor;
        Color resolvedText = _textColor.IsEmpty ? defaultText : _textColor;
        Color resolvedBorder = _borderColor.IsEmpty ? defaultBorder : _borderColor;
        float resolvedBorderWidth = !_borderColor.IsEmpty && defaultBorderWidth <= 0F
            ? 1F
            : defaultBorderWidth;

        if (!Enabled)
        {
            Color disabledBg = dark ? EVColors.DarkBorder : EVColors.LightBorder;
            Color disabledText = dark ? EVColors.DarkPlaceholder : EVColors.LightPlaceholder;
            return (disabledBg, disabledText, disabledBg, 1F);
        }

        return (resolvedFill, resolvedText, resolvedBorder, resolvedBorderWidth);
    }

    private GraphicsPath CreateShapePath(Rectangle rect)
    {
        GraphicsPath path = new GraphicsPath();

        if (_shape == EVButtonShape.Circle)
        {
            int size = Math.Min(rect.Width, rect.Height);
            Rectangle circleRect = new Rectangle(
                rect.X + (rect.Width - size) / 2,
                rect.Y + (rect.Height - size) / 2,
                size,
                size);
            path.AddEllipse(circleRect);
            return path;
        }

        int radius = _shape == EVButtonShape.Pill
            ? Math.Min(rect.Width, rect.Height) / 2
            : _borderRadius;

        int diameter = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
        if (diameter <= 0)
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