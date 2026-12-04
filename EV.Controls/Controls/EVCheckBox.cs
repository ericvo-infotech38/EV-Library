using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EV.Controls.Controls;

[DefaultEvent(nameof(CheckedChanged))]
public class EVCheckBox : UserControl
{
    private bool _checked;
    private bool _isHovered;
    private bool _isPressed;

    private EVControlSize _controlSize = EVControlSize.Medium;
    private EVThemeMode _themeMode = EVThemeMode.Light;

    // Color.Empty = tự dùng màu chuẩn theo ThemeMode + EVColors
    private Color _fillColor = Color.Empty;
    private Color _checkColor = Color.Empty;
    private Color _textColor = Color.Empty;
    private Color _borderColor = Color.Empty;

    public event EventHandler? CheckedChanged;

    public EVCheckBox()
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
    // EV APPEARANCE
    // =========================

    [Category("EV Appearance")]
    [Description("Trạng thái chọn của check box.")]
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
            Invalidate();
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    [Category("EV Appearance")]
    [Description("Nhãn hiển thị bên cạnh hộp chọn.")]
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
    [Description("Kích thước check box (Small, Medium, Large).")]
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
    // EV COLORS (EMPTY = AUTO THEME)
    // =========================

    [Category("EV Colors")]
    [Description("Màu nền ô chọn khi được tích. Để trống (Empty) để tự dùng màu chuẩn theo ThemeMode.")]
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
    [Description("Màu dấu tích bên trong ô chọn. Để trống (Empty) để tự dùng màu trắng.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color CheckColor
    {
        get => _checkColor;
        set
        {
            _checkColor = value;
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
    [Description("Màu viền ô chọn. Để trống (Empty) để tự dùng màu chuẩn theo ThemeMode.")]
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

    private int GetBoxSize() => _controlSize switch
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
            if (Enabled && ClientRectangle.Contains(e.Location))
            {
                Checked = !_checked;
            }
            Invalidate();
        }
    }

    private (Color boxBg, Color checkMark, Color border, Color text) ResolveColors()
    {
        bool dark = _themeMode == EVThemeMode.Dark;

        Color activeBase = _fillColor.IsEmpty ? EVColors.Primary : _fillColor;
        Color activeFill = _isPressed
            ? ControlPaint.Dark(activeBase, 0.12f)
            : (_isHovered ? ControlPaint.Light(activeBase, 0.12f) : activeBase);

        Color uncheckedBg = dark ? EVColors.DarkBackground : EVColors.LightBackground;
        Color boxBg = _checked ? activeFill : uncheckedBg;

        Color checkMark = _checkColor.IsEmpty ? Color.White : _checkColor;

        Color borderDefault = _checked
            ? activeFill
            : (_isHovered ? activeBase : (dark ? EVColors.DarkBorder : EVColors.LightBorder));
        Color border = _borderColor.IsEmpty ? borderDefault : _borderColor;

        Color text = _textColor.IsEmpty
            ? (dark ? EVColors.DarkText : EVColors.LightText)
            : _textColor;

        if (!Enabled)
        {
            boxBg = dark ? EVColors.DarkBackground : Color.FromArgb(243, 244, 246);
            border = dark ? EVColors.DarkBorder : EVColors.LightBorder;
            checkMark = dark ? EVColors.DarkPlaceholder : EVColors.LightPlaceholder;
            text = dark ? EVColors.DarkPlaceholder : EVColors.LightPlaceholder;
        }

        return (boxBg, checkMark, border, text);
    }

    // =========================
    // PAINT
    // =========================

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        (Color boxBg, Color checkColor, Color borderColor, Color textColor) = ResolveColors();

        int size = GetBoxSize();
        int boxDim = Math.Min(size, Math.Max(10, Height - 4));
        float x = 1.5F;
        float y = Math.Max(1.5F, (Height - boxDim) / 2F);
        RectangleF boxRect = new RectangleF(x, y, boxDim, boxDim);

        float radius = Math.Max(3F, boxDim * 0.22F);
        using GraphicsPath boxPath = CreateRoundedPath(boxRect, radius);

        using SolidBrush bgBrush = new SolidBrush(boxBg);
        e.Graphics.FillPath(bgBrush, boxPath);

        float borderWidth = _checked ? 1.5F : 1.25F;
        using Pen borderPen = new Pen(borderColor, borderWidth);
        e.Graphics.DrawPath(borderPen, boxPath);

        if (_checked)
        {
            float penWidth = Math.Max(1.6F, boxDim * 0.12F);
            using Pen checkPen = new Pen(checkColor, penWidth)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            PointF p1 = new PointF(boxRect.X + boxRect.Width * 0.24F, boxRect.Y + boxRect.Height * 0.52F);
            PointF p2 = new PointF(boxRect.X + boxRect.Width * 0.43F, boxRect.Y + boxRect.Height * 0.71F);
            PointF p3 = new PointF(boxRect.X + boxRect.Width * 0.77F, boxRect.Y + boxRect.Height * 0.30F);

            e.Graphics.DrawLines(checkPen, [p1, p2, p3]);
        }

        if (!string.IsNullOrWhiteSpace(Text))
        {
            int textLeft = (int)Math.Ceiling(boxRect.Right) + 8;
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