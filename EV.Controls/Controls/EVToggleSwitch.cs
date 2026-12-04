using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace EV.Controls.Controls;

[DefaultEvent(nameof(CheckedChanged))]
public class EVToggleSwitch : UserControl
{
    private bool _checked;
    private EVControlSize _switchSize = EVControlSize.Medium;
    private EVThemeMode _themeMode = EVThemeMode.Light;
    private bool _isHovered;

    // Color.Empty = tự dùng màu chuẩn theo ThemeMode & EVColors
    private Color _checkedTrackColor = Color.Empty;
    private Color _uncheckedTrackColor = Color.Empty;
    private Color _checkedThumbColor = Color.Empty;
    private Color _uncheckedThumbColor = Color.Empty;

    public event EventHandler? CheckedChanged;

    public EVToggleSwitch()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.Selectable,
            true);

        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        ApplySwitchSize();
    }

    // =========================
    // APPEARANCE & BEHAVIOR
    // =========================

    [Category("EV Appearance")]
    [Description("Trạng thái bật (true) hoặc tắt (false) của công tắc.")]
    [DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value) return;
            _checked = value;
            Invalidate();
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    [Category("EV Appearance")]
    [Description("Kích thước công tắc đồng bộ với EVControlSize (Small, Medium, Large).")]
    [DefaultValue(EVControlSize.Medium)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVControlSize SwitchSize
    {
        get => _switchSize;
        set
        {
            _switchSize = value;
            ApplySwitchSize();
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

    // =========================
    // CUSTOM COLORS (EMPTY = AUTO THEME)
    // =========================

    [Category("EV Colors")]
    [Description("Màu thanh trượt khi bật. Để trống (Empty) để tự dùng màu chuẩn của Theme.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color CheckedTrackColor
    {
        get => _checkedTrackColor;
        set
        {
            _checkedTrackColor = value;
            Invalidate();
        }
    }

    [Category("EV Colors")]
    [Description("Màu thanh trượt khi tắt. Để trống (Empty) để tự dùng màu chuẩn của Theme.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color UncheckedTrackColor
    {
        get => _uncheckedTrackColor;
        set
        {
            _uncheckedTrackColor = value;
            Invalidate();
        }
    }

    [Category("EV Colors")]
    [Description("Màu nút gạt tròn khi bật. Để trống (Empty) để tự dùng màu chuẩn của Theme.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color CheckedThumbColor
    {
        get => _checkedThumbColor;
        set
        {
            _checkedThumbColor = value;
            Invalidate();
        }
    }

    [Category("EV Colors")]
    [Description("Màu nút gạt tròn khi tắt. Để trống (Empty) để tự dùng màu chuẩn của Theme.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color UncheckedThumbColor
    {
        get => _uncheckedThumbColor;
        set
        {
            _uncheckedThumbColor = value;
            Invalidate();
        }
    }

    // =========================
    // LAYOUT & INTERACTION
    // =========================

    private Size GetTrackSize() => _switchSize switch
    {
        EVControlSize.Small => new Size(36, 20),
        EVControlSize.Medium => new Size(44, 24),
        EVControlSize.Large => new Size(52, 28),
        _ => new Size(44, 24)
    };

    private void ApplySwitchSize()
    {
        Size track = GetTrackSize();
        Size = track;
        MinimumSize = track;
        MaximumSize = track;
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
        Invalidate();
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        if (!Enabled) return;
        Checked = !_checked;
    }

    // =========================
    // PAINT
    // =========================

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        int trackWidth = Math.Max(20, Width - 1);
        int trackHeight = Math.Max(14, Height - 1);
        Rectangle trackRect = new Rectangle(0, 0, trackWidth, trackHeight);

        bool dark = _themeMode == EVThemeMode.Dark;

        Color baseCheckedTrack = _checkedTrackColor.IsEmpty ? EVColors.Primary : _checkedTrackColor;
        Color baseUncheckedTrack = _uncheckedTrackColor.IsEmpty
            ? (dark ? EVColors.DarkBorder : Color.FromArgb(209, 213, 219))
            : _uncheckedTrackColor;

        Color trackColor;
        if (!Enabled)
        {
            trackColor = dark ? EVColors.DarkBorder : EVColors.LightBorder;
        }
        else if (_checked)
        {
            trackColor = _isHovered ? ControlPaint.Light(baseCheckedTrack, 0.08F) : baseCheckedTrack;
        }
        else
        {
            trackColor = _isHovered
                ? (dark ? EVColors.DarkPlaceholder : ControlPaint.Dark(baseUncheckedTrack, 0.12F))
                : baseUncheckedTrack;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using GraphicsPath trackPath = CreateCapsulePath(trackRect);
        using SolidBrush trackBrush = new SolidBrush(trackColor);
        e.Graphics.FillPath(trackBrush, trackPath);

        int padding = 2;
        int thumbDiameter = Math.Max(8, trackHeight - padding * 2);
        int thumbX = _checked
            ? trackRect.Right - padding - thumbDiameter
            : trackRect.X + padding;
        int thumbY = trackRect.Y + padding;

        Rectangle thumbRect = new Rectangle(thumbX, thumbY, thumbDiameter, thumbDiameter);

        Color thumbColor;
        if (!Enabled)
        {
            thumbColor = dark ? EVColors.DarkBackground : Color.FromArgb(243, 244, 246);
        }
        else if (_checked)
        {
            thumbColor = _checkedThumbColor.IsEmpty ? Color.White : _checkedThumbColor;
        }
        else
        {
            thumbColor = _uncheckedThumbColor.IsEmpty ? Color.White : _uncheckedThumbColor;
        }

        using SolidBrush thumbBrush = new SolidBrush(thumbColor);
        e.Graphics.FillEllipse(thumbBrush, thumbRect);
    }

    private static GraphicsPath CreateCapsulePath(Rectangle rect)
    {
        GraphicsPath path = new GraphicsPath();
        int diameter = Math.Min(rect.Width, rect.Height);
        if (diameter <= 1)
        {
            path.AddRectangle(rect);
            return path;
        }

        path.AddArc(rect.X, rect.Y, diameter, diameter, 90, 180);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 180);
        path.CloseFigure();
        return path;
    }
}