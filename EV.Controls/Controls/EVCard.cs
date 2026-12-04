using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EV.Controls.Controls;

public enum EVCardAccentPosition
{
    None,
    Left,
    Top,
    Bottom
}

public class EVCard : Panel
{
    private EVThemeMode _themeMode = EVThemeMode.Light;
    private EVCardAccentPosition _accentPosition = EVCardAccentPosition.None;

    private string _headerText = string.Empty;
    private bool _showHeader = false;
    private bool _showHeaderDivider = true;
    private int _headerHeight = 36;

    private int _borderRadius = 10;
    private int _borderThickness = 1;
    private int _accentThickness = 4;
    private bool _showBorder = true;

    // Color.Empty = tự Resolve theo ThemeMode + EVColors
    private Color _fillColor = Color.Empty;
    private Color _textColor = Color.Empty;
    private Color _borderColor = Color.Empty;
    private Color _accentColor = Color.Empty;
    private Color _headerColor = Color.Empty;

    public EVCard()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        Padding = new Padding(16);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        ApplyThemeVisuals();
    }

    // =========================
    // EV APPEARANCE
    // =========================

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
    [Description("Tiêu đề hiển thị trên phần đầu của Card.")]
    [DefaultValue("")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [AllowNull]
    public string HeaderText
    {
        get => _headerText;
        set
        {
            _headerText = value ?? string.Empty;
            if (_showHeader)
                Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Hiển thị vùng thanh tiêu đề riêng ở đầu Card.")]
    [DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowHeader
    {
        get => _showHeader;
        set
        {
            _showHeader = value;
            PerformLayout();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Chiều cao phần tiêu đề của Card.")]
    [DefaultValue(36)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int HeaderHeight
    {
        get => _headerHeight;
        set
        {
            _headerHeight = Math.Clamp(value, 24, 80);
            PerformLayout();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Hiển thị đường kẻ phân cách dưới phần tiêu đề của Card.")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowHeaderDivider
    {
        get => _showHeaderDivider;
        set
        {
            _showHeaderDivider = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Vị trí dải màu nhấn trạng thái trên Card (None, Left, Top, Bottom).")]
    [DefaultValue(EVCardAccentPosition.None)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVCardAccentPosition AccentPosition
    {
        get => _accentPosition;
        set
        {
            _accentPosition = value;
            PerformLayout();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Độ dày dải màu nhấn trạng thái.")]
    [DefaultValue(4)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int AccentThickness
    {
        get => _accentThickness;
        set
        {
            _accentThickness = Math.Clamp(value, 2, 12);
            PerformLayout();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Bán kính bo góc của thẻ.")]
    [DefaultValue(10)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int BorderRadius
    {
        get => _borderRadius;
        set
        {
            _borderRadius = Math.Max(0, value);
            UpdateControlRegion();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Hiển thị đường viền quanh thẻ.")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowBorder
    {
        get => _showBorder;
        set
        {
            _showBorder = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Độ dày đường viền của thẻ.")]
    [DefaultValue(1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int BorderThickness
    {
        get => _borderThickness;
        set
        {
            _borderThickness = Math.Clamp(value, 1, 6);
            Invalidate();
        }
    }

    // =========================
    // EV COLORS (EMPTY = AUTO)
    // =========================

    [Category("EV Colors")]
    [Description("Màu nền thẻ. Để trống (Empty) để tự dùng theo ThemeMode.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            ApplyThemeVisuals();
            Invalidate();
        }
    }

    [Category("EV Colors")]
    [Description("Màu chữ mặc định bên trong thẻ. Để trống (Empty) để tự dùng theo ThemeMode.")]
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

    [Category("EV Colors")]
    [Description("Màu viền thẻ. Để trống (Empty) để tự dùng theo ThemeMode.")]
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

    [Category("EV Colors")]
    [Description("Màu nhấn cho dải trạng thái. Để trống để dùng EVColors.Primary.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color AccentColor
    {
        get => _accentColor;
        set
        {
            _accentColor = value;
            Invalidate();
        }
    }

    [Category("EV Colors")]
    [Description("Màu nền phần header của Card. Để trống để tự hòa theo ThemeMode.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HeaderFillColor
    {
        get => _headerColor;
        set
        {
            _headerColor = value;
            Invalidate();
        }
    }

    [Category("EV Colors")]
    [Description("Alias của HeaderFillColor.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HeaderColor
    {
        get => _headerColor;
        set
        {
            _headerColor = value;
            Invalidate();
        }
    }

    // =========================
    // LAYOUT & PAINTING
    // =========================

    public override Rectangle DisplayRectangle
    {
        get
        {
            Rectangle rect = base.DisplayRectangle;
            int topExtra = 0;
            int leftExtra = 0;
            int bottomExtra = 0;

            if (_showHeader)
                topExtra += _headerHeight;

            if (_accentPosition == EVCardAccentPosition.Left)
                leftExtra += _accentThickness;
            else if (_accentPosition == EVCardAccentPosition.Top)
                topExtra += _accentThickness;
            else if (_accentPosition == EVCardAccentPosition.Bottom)
                bottomExtra += _accentThickness;

            int x = rect.X + leftExtra;
            int y = rect.Y + topExtra;
            int w = Math.Max(1, rect.Width - leftExtra);
            int h = Math.Max(1, rect.Height - topExtra - bottomExtra);

            return new Rectangle(x, y, w, h);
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

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateControlRegion();
        Invalidate();
    }

    private void UpdateControlRegion()
    {
        if (_borderRadius > 0 && Width > 2 && Height > 2)
        {
            using GraphicsPath path = CreateRoundedPath(new RectangleF(0, 0, Width, Height), _borderRadius);
            Region = new Region(path);
        }
        else if (Region != null)
        {
            Region.Dispose();
            Region = null;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        (Color backColor, Color foreColor, Color borderColor, Color accentColor, Color headerColor) = ResolveColors();

        using SolidBrush bgBrush = new SolidBrush(backColor);
        e.Graphics.FillRectangle(bgBrush, ClientRectangle);

        // Vẽ phần Header nếu bật
        if (_showHeader && Height > 0)
        {
            int h = Math.Min(_headerHeight, Height);
            using SolidBrush headerBrush = new SolidBrush(headerColor);
            e.Graphics.FillRectangle(headerBrush, 0, 0, Width, h);

            if (!string.IsNullOrWhiteSpace(_headerText))
            {
                int textLeft = Padding.Left + (_accentPosition == EVCardAccentPosition.Left ? _accentThickness : 0);
                Rectangle headerTextRect = new Rectangle(
                    textLeft,
                    0,
                    Math.Max(10, Width - textLeft - Padding.Right),
                    h);

                using Font headerFont = new Font(Font.FontFamily, Font.Size + 0.5F, FontStyle.Bold);
                TextRenderer.DrawText(
                    e.Graphics,
                    _headerText,
                    headerFont,
                    headerTextRect,
                    foreColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }

            if (_showHeaderDivider && h < Height)
            {
                using Pen divPen = new Pen(borderColor, 1F);
                e.Graphics.DrawLine(divPen, 0, h - 1, Width, h - 1);
            }
        }

        // Vẽ dải Accent trạng thái
        if (_accentPosition != EVCardAccentPosition.None && Width > 0 && Height > 0)
        {
            using SolidBrush accentBrush = new SolidBrush(accentColor);
            switch (_accentPosition)
            {
                case EVCardAccentPosition.Left:
                    e.Graphics.FillRectangle(accentBrush, 0, 0, _accentThickness, Height);
                    break;
                case EVCardAccentPosition.Top:
                    e.Graphics.FillRectangle(accentBrush, 0, 0, Width, _accentThickness);
                    break;
                case EVCardAccentPosition.Bottom:
                    e.Graphics.FillRectangle(accentBrush, 0, Height - _accentThickness, Width, _accentThickness);
                    break;
            }
        }

        // Vẽ viền quanh Card
        if (_showBorder)
        {
            float penWidth = _borderThickness;
            float half = penWidth / 2F;

            RectangleF borderRect = new RectangleF(
                half,
                half,
                Math.Max(1F, Width - penWidth),
                Math.Max(1F, Height - penWidth));

            using Pen borderPen = new Pen(borderColor, penWidth)
            {
                LineJoin = LineJoin.Round
            };

            if (_borderRadius > 0)
            {
                using GraphicsPath borderPath = CreateRoundedPath(borderRect, Math.Max(0F, _borderRadius - half));
                e.Graphics.DrawPath(borderPen, borderPath);
            }
            else
            {
                e.Graphics.DrawRectangle(borderPen, borderRect.X, borderRect.Y, borderRect.Width, borderRect.Height);
            }
        }
    }

    // =========================
    // THEME HELPERS
    // =========================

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

    private (Color backColor, Color foreColor, Color borderColor, Color accentColor, Color headerColor) ResolveColors()
    {
        bool dark = IsDarkThemeActive();

        Color resolvedBack = _fillColor.IsEmpty
            ? (dark ? Color.FromArgb(30, 30, 35) : Color.White)
            : _fillColor;

        Color resolvedFore = _textColor.IsEmpty
            ? (dark ? EVColors.DarkText : EVColors.LightText)
            : _textColor;

        Color resolvedBorder = _borderColor.IsEmpty
            ? (dark ? EVColors.DarkBorder : EVColors.LightBorder)
            : _borderColor;

        Color resolvedAccent = _accentColor.IsEmpty ? EVColors.Primary : _accentColor;

        Color resolvedHeader = _headerColor.IsEmpty
            ? (dark ? Color.FromArgb(39, 39, 46) : Color.FromArgb(248, 250, 252))
            : _headerColor;

        return (resolvedBack, resolvedFore, resolvedBorder, resolvedAccent, resolvedHeader);
    }

    private void ApplyThemeVisuals()
    {
        (Color back, Color fore, _, _, _) = ResolveColors();
        BackColor = back;
        ForeColor = fore;
    }

    private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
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