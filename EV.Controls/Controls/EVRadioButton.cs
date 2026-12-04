using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EV.Controls.Controls;

[DefaultEvent(nameof(CheckedChanged))]
public class EVRadioButton : UserControl
{
    private bool _checked;
    private bool _isHovered;
    private bool _isPressed;

    private EVControlSize _controlSize = EVControlSize.Medium;
    private EVThemeMode _themeMode = EVThemeMode.Light;

    // Color.Empty = tự dùng màu chuẩn theo ThemeMode + EVColors
    private Color _fillColor = Color.Empty;
    private Color _textColor = Color.Empty;
    private Color _borderColor = Color.Empty;

    public event EventHandler? CheckedChanged;

    public EVRadioButton()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        BackColor = Color.Transparent;
        MinimumSize = new Size(24, 24);
        Size = new Size(160, 28);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        Cursor = Cursors.Hand;
    }

    // =========================
    // APPEARANCE
    // =========================

    [Category("EV Appearance")]
    [Description("Trạng thái chọn của radio button.")]
    [DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value)
                return;

            _checked = value;

            if (_checked)
            {
                UncheckSiblings();
            }

            Invalidate();
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    [Category("EV Appearance")]
    [Description("Nhãn hiển thị bên cạnh nút chọn.")]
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

    [Category("EV Appearance")]
    [Description("Kích thước nút radio (Small, Medium, Large).")]
    [DefaultValue(EVControlSize.Medium)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVControlSize ControlSize
    {
        get => _controlSize;
        set
        {
            _controlSize = value;
            UpdateFontForSize();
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
    [Description("Màu chấm tròn bên trong khi được chọn. Để trống (Empty) để tự dùng màu chuẩn theo ThemeMode.")]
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
    [Description("Màu chữ nhãn. Để trống (Empty) để tự dùng màu chuẩn theo ThemeMode.")]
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
    [Description("Màu viền vòng tròn radio. Để trống (Empty) để tự dùng màu chuẩn theo ThemeMode.")]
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
    // INTERACTION & LAYOUT
    // =========================

    private void UncheckSiblings()
    {
        if (Parent is null)
            return;

        foreach (Control sibling in Parent.Controls)
        {
            if (sibling is EVRadioButton radio && !ReferenceEquals(radio, this) && radio.Checked)
            {
                radio.Checked = false;
            }
        }
    }

    private int GetCircleSize() => _controlSize switch
    {
        EVControlSize.Small => 16,
        EVControlSize.Medium => 18,
        EVControlSize.Large => 20,
        _ => 18
    };

    private float GetFontSize() => _controlSize == EVControlSize.Small ? 9F : 9.5F;

    private void UpdateFontForSize()
    {
        if (IsDisposed)
            return;

        float targetSize = GetFontSize();
        if (Math.Abs(Font.Size - targetSize) <= 0.01F)
            return;

        Font = new Font("Segoe UI", targetSize, FontStyle.Regular);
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
        _isPressed = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && Enabled)
        {
            _isPressed = true;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == MouseButtons.Left && _isPressed)
        {
            _isPressed = false;
            if (Enabled && ClientRectangle.Contains(e.Location) && !_checked)
            {
                Checked = true;
            }
            Invalidate();
        }
    }

    private (Color circleBg, Color dotColor, Color border, Color text) ResolveColors()
    {
        bool dark = _themeMode == EVThemeMode.Dark;

        Color circleBg = dark ? EVColors.DarkBackground : EVColors.LightBackground;
        Color activeAccent = _isPressed ? EVColors.PrimaryPressed : (_isHovered ? EVColors.PrimaryHover : EVColors.Primary);
        Color dotColor = _fillColor.IsEmpty ? activeAccent : _fillColor;

        Color borderDefault = _checked
            ? dotColor
            : (_isHovered ? EVColors.Primary : (dark ? EVColors.DarkBorder : EVColors.LightBorder));

        Color border = _borderColor.IsEmpty ? borderDefault : _borderColor;
        Color text = _textColor.IsEmpty ? (dark ? EVColors.DarkText : EVColors.LightText) : _textColor;

        if (!Enabled)
        {
            circleBg = dark ? EVColors.DarkBackground : Color.FromArgb(243, 244, 246);
            border = dark ? EVColors.DarkBorder : EVColors.LightBorder;
            dotColor = dark ? EVColors.DarkPlaceholder : EVColors.LightPlaceholder;
            text = dark ? EVColors.DarkPlaceholder : EVColors.LightPlaceholder;
        }

        return (circleBg, dotColor, border, text);
    }

    // =========================
    // PAINT
    // =========================

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        (Color circleBg, Color dotColor, Color borderColor, Color textColor) = ResolveColors();

        int size = GetCircleSize();
        int diameter = Math.Min(size, Math.Max(10, Height - 4));
        float x = 1.5F;
        float y = Math.Max(1.5F, (Height - diameter) / 2F);
        RectangleF circleRect = new RectangleF(x, y, diameter, diameter);

        using SolidBrush bgBrush = new SolidBrush(circleBg);
        e.Graphics.FillEllipse(bgBrush, circleRect);

        float borderWidth = _checked ? 1.75F : 1.25F;
        using Pen borderPen = new Pen(borderColor, borderWidth);
        e.Graphics.DrawEllipse(borderPen, circleRect);

        if (_checked)
        {
            float dotDiameter = Math.Max(6F, diameter * 0.48F);
            float dotX = circleRect.X + (circleRect.Width - dotDiameter) / 2F;
            float dotY = circleRect.Y + (circleRect.Height - dotDiameter) / 2F;

            using SolidBrush dotBrush = new SolidBrush(dotColor);
            e.Graphics.FillEllipse(dotBrush, dotX, dotY, dotDiameter, dotDiameter);
        }

        if (!string.IsNullOrWhiteSpace(Text))
        {
            int textLeft = (int)Math.Ceiling(circleRect.Right) + 8;
            Rectangle textRect = new Rectangle(
                textLeft,
                0,
                Math.Max(10, Width - textLeft - 2),
                Height);

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}