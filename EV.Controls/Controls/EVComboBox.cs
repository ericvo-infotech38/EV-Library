using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EV.Controls.Controls;

public class EVComboBox : ComboBox
{
    private EVThemeMode _themeMode = EVThemeMode.Light;
    private int _borderRadius = 6;
    private int _borderThickness = 1;
    private bool _isHovered;

    // Color.Empty = tự Resolve theo ThemeMode + EVColors
    private Color _fillColor = Color.Empty;
    private Color _textColor = Color.Empty;
    private Color _borderColor = Color.Empty;
    private Color _accentColor = Color.Empty;

    public EVComboBox()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        DropDownStyle = ComboBoxStyle.DropDownList;
        DrawMode = DrawMode.OwnerDrawFixed;
        FlatStyle = FlatStyle.Flat;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        ItemHeight = 26;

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
    [Description("Bán kính bo góc của ô chọn.")]
    [DefaultValue(6)]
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
    [Description("Độ dày viền của ô chọn.")]
    [DefaultValue(1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int BorderThickness
    {
        get => _borderThickness;
        set
        {
            _borderThickness = Math.Clamp(value, 1, 4);
            Invalidate();
        }
    }

    // =========================
    // EV COLORS (EMPTY = AUTO)
    // =========================

    [Category("EV Colors")]
    [Description("Màu nền ô chọn. Để trống (Empty) để tự dùng theo ThemeMode.")]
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
    [Description("Màu chữ. Để trống (Empty) để tự dùng theo ThemeMode.")]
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
    [Description("Màu viền mặc định. Để trống (Empty) để tự dùng theo ThemeMode.")]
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
    [Description("Màu nhấn khi focus hoặc chọn item. Để trống để dùng EVColors.Primary.")]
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

    // =========================
    // PARENT & INTERACTION
    // =========================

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

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _isHovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _isHovered = false;
        Invalidate();
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    protected override void OnSelectedIndexChanged(EventArgs e)
    {
        base.OnSelectedIndexChanged(e);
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

    // =========================
    // PAINTING
    // =========================

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        (Color backColor, Color foreColor, Color borderColor, Color accentColor) = ResolveColors();

        using SolidBrush bgBrush = new SolidBrush(backColor);
        e.Graphics.FillRectangle(bgBrush, ClientRectangle);

        int arrowAreaWidth = 28;
        Rectangle textRect = new Rectangle(10, 0, Math.Max(10, Width - arrowAreaWidth - 10), Height);

        string displayText = SelectedItem?.ToString() ?? Text ?? string.Empty;
        if (!string.IsNullOrEmpty(displayText))
        {
            TextRenderer.DrawText(
                e.Graphics,
                displayText,
                Font,
                textRect,
                Enabled ? foreColor : Color.FromArgb(140, foreColor),
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }

        // Vẽ mũi tên xổ xuống
        float cx = Width - arrowAreaWidth / 2F;
        float cy = Height / 2F;
        using Pen arrowPen = new Pen(Focused || _isHovered ? accentColor : foreColor, 1.6F)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };

        e.Graphics.DrawLine(arrowPen, cx - 4F, cy - 1.5F, cx, cy + 2.5F);
        e.Graphics.DrawLine(arrowPen, cx, cy + 2.5F, cx + 4F, cy - 1.5F);

        // Vẽ viền
        Color activeBorder = Focused || DroppedDown || _isHovered ? accentColor : borderColor;
        float penWidth = Focused || DroppedDown ? _borderThickness + 0.5F : _borderThickness;
        float half = penWidth / 2F;

        RectangleF borderRect = new RectangleF(
            half,
            half,
            Math.Max(1F, Width - penWidth),
            Math.Max(1F, Height - penWidth));

        using Pen borderPen = new Pen(activeBorder, penWidth);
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

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0)
            return;

        (Color backColor, Color foreColor, _, Color accentColor) = ResolveColors();
        bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

        Color itemBg = isSelected ? accentColor : backColor;
        Color itemFg = isSelected ? Color.White : foreColor;

        using SolidBrush bgBrush = new SolidBrush(itemBg);
        e.Graphics.FillRectangle(bgBrush, e.Bounds);

        string itemText = Items[e.Index]?.ToString() ?? string.Empty;
        Rectangle textRect = new Rectangle(e.Bounds.X + 10, e.Bounds.Y, Math.Max(10, e.Bounds.Width - 16), e.Bounds.Height);

        TextRenderer.DrawText(
            e.Graphics,
            itemText,
            Font,
            textRect,
            itemFg,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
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

    private (Color backColor, Color foreColor, Color borderColor, Color accentColor) ResolveColors()
    {
        bool dark = IsDarkThemeActive();

        Color resolvedBack = _fillColor.IsEmpty
            ? (dark ? Color.FromArgb(39, 39, 42) : Color.White)
            : _fillColor;

        Color resolvedFore = _textColor.IsEmpty
            ? (dark ? EVColors.DarkText : EVColors.LightText)
            : _textColor;

        Color resolvedBorder = _borderColor.IsEmpty
            ? (dark ? EVColors.DarkBorder : EVColors.LightBorder)
            : _borderColor;

        Color resolvedAccent = _accentColor.IsEmpty ? EVColors.Primary : _accentColor;

        return (resolvedBack, resolvedFore, resolvedBorder, resolvedAccent);
    }

    private void ApplyThemeVisuals()
    {
        (Color back, Color fore, _, _) = ResolveColors();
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