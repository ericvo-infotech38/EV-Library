using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EV.Controls.Controls;

public enum EVProgressStyle
{
    Linear,
    Spinner
}

public enum EVSpinnerMode
{
    LedChase,
    Arc
}

public class EVProgressBar : Control
{
    private readonly System.Windows.Forms.Timer _spinTimer;

    private EVThemeMode _themeMode = EVThemeMode.Light;
    private EVProgressStyle _progressStyle = EVProgressStyle.Linear;
    private EVSpinnerMode _spinnerMode = EVSpinnerMode.LedChase;

    private int _minimum = 0;
    private int _maximum = 100;
    private int _value = 0;

    private int _borderRadius = 6;
    private int _borderThickness = 1;
    private float _strokeThickness = 3.5F;
    private float _spinnerAngle = 0F;
    private float _sweepAngle = 75F;
    private int _animationSpeed = 16;
    private int _ledCount = 10;

    private bool _showBorder = true;
    private bool _showPercentage = true;
    private bool _isSpinning = true;
    private bool _indeterminateSpinner = true;

    // Color.Empty = tự Resolve theo ThemeMode + EVColors
    private Color _fillColor = Color.Empty;
    private Color _progressColor = Color.Empty;
    private Color _textColor = Color.Empty;
    private Color _borderColor = Color.Empty;

    public EVProgressBar()
    {
        SetStyle(
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        Size = new Size(240, 22);
        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

        _spinTimer = new System.Windows.Forms.Timer { Interval = _animationSpeed };
        _spinTimer.Tick += (_, _) =>
        {
            if (_progressStyle == EVProgressStyle.Spinner && _indeterminateSpinner && _isSpinning && Enabled && Visible)
            {
                _spinnerAngle = (_spinnerAngle + 6F) % 360F;
                Invalidate();
            }
        };

        UpdateTimerState();
        ApplyThemeVisuals();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _spinTimer.Dispose();
        }
        base.Dispose(disposing);
    }

    private float DpiScale => DeviceDpi > 0 ? DeviceDpi / 96F : 1F;

    // =========================
    // EV APPEARANCE & VALUE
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
    [Description("Kiểu hiển thị tiến trình: thanh ngang (Linear) hoặc vòng tròn (Spinner).")]
    [DefaultValue(EVProgressStyle.Linear)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVProgressStyle ProgressStyle
    {
        get => _progressStyle;
        set
        {
            if (_progressStyle == value)
                return;

            _progressStyle = value;
            if (_progressStyle == EVProgressStyle.Spinner && Width == 240 && Height == 22)
            {
                Size = new Size(72, 72);
            }
            UpdateControlRegion();
            UpdateTimerState();
            ApplyThemeVisuals();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Kiểu vẽ vòng xoay: dây đèn LED đuổi nhau (LedChase) hoặc cung tròn (Arc).")]
    [DefaultValue(EVSpinnerMode.LedChase)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVSpinnerMode SpinnerMode
    {
        get => _spinnerMode;
        set
        {
            _spinnerMode = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Số lượng hạt LED xếp quanh vòng tròn khi SpinnerMode = LedChase.")]
    [DefaultValue(10)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int LedCount
    {
        get => _ledCount;
        set
        {
            _ledCount = Math.Clamp(value, 6, 24);
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Giá trị nhỏ nhất của tiến trình.")]
    [DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Minimum
    {
        get => _minimum;
        set
        {
            _minimum = value;
            if (_maximum < _minimum)
                _maximum = _minimum;
            Value = _value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Giá trị lớn nhất của tiến trình.")]
    [DefaultValue(100)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Maximum
    {
        get => _maximum;
        set
        {
            _maximum = Math.Max(_minimum, value);
            Value = _value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Giá trị hiện tại của tiến trình.")]
    [DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Value
    {
        get => _value;
        set
        {
            int clamped = Math.Clamp(value, _minimum, _maximum);
            if (_value == clamped)
                return;

            _value = clamped;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Bán kính bo góc (khi ProgressStyle = Linear).")]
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
    [Description("Hiển thị đường viền (khi ProgressStyle = Linear).")]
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
    [Description("Độ dày đường viền (khi ProgressStyle = Linear).")]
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

    [Category("EV Appearance")]
    [Description("Hiển thị chữ phần trăm.")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowPercentage
    {
        get => _showPercentage;
        set
        {
            _showPercentage = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Độ dày nét vẽ hoặc kích thước hạt LED của vòng tròn.")]
    [DefaultValue(3.5F)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float StrokeThickness
    {
        get => _strokeThickness;
        set
        {
            _strokeThickness = Math.Clamp(value, 1.5F, 12F);
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Độ dài cung tròn (độ) khi SpinnerMode = Arc và quay liên tục.")]
    [DefaultValue(75F)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float SweepAngle
    {
        get => _sweepAngle;
        set
        {
            _sweepAngle = Math.Clamp(value, 20F, 300F);
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Bật/tắt tự quay khi Spinner ở chế độ quay liên tục.")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsSpinning
    {
        get => _isSpinning;
        set
        {
            _isSpinning = value;
            UpdateTimerState();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("True = Spinner quay vô hạn; False = Spinner hiển thị tiến độ theo Value/Maximum.")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IndeterminateSpinner
    {
        get => _indeterminateSpinner;
        set
        {
            _indeterminateSpinner = value;
            UpdateTimerState();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Khoảng thời gian giữa mỗi khung hình (ms) khi Spinner quay.")]
    [DefaultValue(16)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int AnimationSpeed
    {
        get => _animationSpeed;
        set
        {
            _animationSpeed = Math.Clamp(value, 8, 100);
            _spinTimer.Interval = _animationSpeed;
        }
    }

    // =========================
    // EV COLORS (EMPTY = AUTO)
    // =========================

    [Category("EV Colors")]
    [Description("Màu nền rãnh tiến trình. Để trống để tự dùng theo ThemeMode.")]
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
    [Description("Màu phần tiến trình hoặc hạt LED. Để trống để dùng EVColors.Primary.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color ProgressColor
    {
        get => _progressColor;
        set
        {
            _progressColor = value;
            Invalidate();
        }
    }

    [Category("EV Colors")]
    [Description("Màu chữ phần trăm. Để trống để tự tương phản hoặc theo ThemeMode.")]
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
    [Description("Màu viền thanh tiến trình. Để trống để tự dùng theo ThemeMode.")]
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
    // LAYOUT & PAINTING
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

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        UpdateTimerState();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        UpdateTimerState();
        Invalidate();
    }

    private void UpdateTimerState()
    {
        if (!DesignMode && _progressStyle == EVProgressStyle.Spinner && _indeterminateSpinner && _isSpinning && Enabled && Visible)
            _spinTimer.Start();
        else
            _spinTimer.Stop();
    }

    private void UpdateControlRegion()
    {
        if (_progressStyle == EVProgressStyle.Linear && _borderRadius > 0 && Width > 2 && Height > 2)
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
        (Color trackColor, Color barColor, Color textColor, Color borderColor) = ResolveColors();

        float span = Math.Max(1F, _maximum - _minimum);
        float ratio = Math.Clamp((_value - _minimum) / span, 0F, 1F);

        if (_progressStyle == EVProgressStyle.Spinner)
        {
            PaintSpinner(e.Graphics, trackColor, barColor, textColor, ratio);
            return;
        }

        using SolidBrush trackBrush = new SolidBrush(trackColor);
        e.Graphics.FillRectangle(trackBrush, ClientRectangle);

        int inset = _showBorder ? _borderThickness : 0;
        int innerWidth = Math.Max(0, Width - inset * 2);
        int innerHeight = Math.Max(0, Height - inset * 2);
        int fillWidth = (int)Math.Round(innerWidth * ratio);

        if (fillWidth > 0 && innerHeight > 0)
        {
            RectangleF fillRect = new RectangleF(inset, inset, fillWidth, innerHeight);
            float fillRadius = Math.Max(0F, _borderRadius - inset);

            using SolidBrush barBrush = new SolidBrush(barColor);
            if (fillRadius > 0F)
            {
                using GraphicsPath fillPath = CreateRoundedPath(fillRect, fillRadius);
                e.Graphics.FillPath(barBrush, fillPath);
            }
            else
            {
                e.Graphics.FillRectangle(barBrush, fillRect);
            }
        }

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

        if (_showPercentage)
        {
            int percent = (int)Math.Round(ratio * 100F);
            string label = $"{percent}%";

            Color resolvedText = !_textColor.IsEmpty
                ? textColor
                : (ratio > 0.52F ? GetContrastingTextColor(barColor) : GetContrastingTextColor(trackColor));

            TextRenderer.DrawText(
                e.Graphics,
                label,
                Font,
                ClientRectangle,
                resolvedText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    private void PaintSpinner(Graphics g, Color trackColor, Color barColor, Color textColor, float ratio)
    {
        if (_spinnerMode == EVSpinnerMode.LedChase && _indeterminateSpinner)
        {
            PaintLedChase(g, barColor);
        }
        else
        {
            float penWidth = Math.Max(1.5F, _strokeThickness * DpiScale);
            float half = penWidth / 2F + 1F;
            float diameter = Math.Max(8F, Math.Min(Width, Height) - half * 2F);
            float x = (Width - diameter) / 2F;
            float y = (Height - diameter) / 2F;
            RectangleF arcRect = new RectangleF(x, y, diameter, diameter);

            using Pen trackPen = new Pen(trackColor, penWidth);
            g.DrawArc(trackPen, arcRect, 0F, 360F);

            using Pen activePen = new Pen(barColor, penWidth)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            if (_indeterminateSpinner)
            {
                g.DrawArc(activePen, arcRect, _spinnerAngle, _sweepAngle);
            }
            else
            {
                float sweep = 360F * ratio;
                if (sweep > 0.5F)
                    g.DrawArc(activePen, arcRect, -90F, sweep);
            }
        }

        if (_showPercentage)
        {
            int percent = (int)Math.Round(ratio * 100F);
            TextRenderer.DrawText(
                g,
                $"{percent}%",
                Font,
                ClientRectangle,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    private void PaintLedChase(Graphics g, Color barColor)
    {
        float thickness = Math.Max(1.5F, _strokeThickness * DpiScale);
        float maxDot = Math.Clamp(thickness * 1.4F, 3.5F, Math.Max(4F, Math.Min(Width, Height) * 0.16F));
        float margin = maxDot / 2F + 2F;
        float diameter = Math.Max(12F, Math.Min(Width, Height) - margin * 2F);
        float radius = diameter / 2F;
        float cx = Width / 2F;
        float cy = Height / 2F;

        float headPhase = (_spinnerAngle / 360F) * _ledCount;

        for (int i = 0; i < _ledCount; i++)
        {
            float lag = (headPhase - i + _ledCount) % _ledCount;
            float intensity = Math.Clamp(1F - (lag / _ledCount), 0.15F, 1F);
            int alpha = (int)Math.Round(intensity * 255F);

            float dotSize = maxDot * (0.72F + 0.28F * intensity);

            double angleRad = (-90.0 + i * (360.0 / _ledCount)) * Math.PI / 180.0;
            float dx = cx + (float)(Math.Cos(angleRad) * radius);
            float dy = cy + (float)(Math.Sin(angleRad) * radius);

            Color dotColor = Color.FromArgb(alpha, barColor);
            using SolidBrush dotBrush = new SolidBrush(dotColor);
            g.FillEllipse(dotBrush, dx - dotSize / 2F, dy - dotSize / 2F, dotSize, dotSize);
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

    private (Color trackColor, Color barColor, Color textColor, Color borderColor) ResolveColors()
    {
        bool dark = IsDarkThemeActive();

        Color resolvedTrack = _fillColor.IsEmpty
            ? (dark ? Color.FromArgb(45, 45, 50) : Color.FromArgb(226, 232, 240))
            : _fillColor;

        Color resolvedBar = _progressColor.IsEmpty ? EVColors.Primary : _progressColor;

        Color resolvedText = _textColor.IsEmpty
            ? (dark ? EVColors.DarkText : EVColors.LightText)
            : _textColor;

        Color resolvedBorder = _borderColor.IsEmpty
            ? (dark ? EVColors.DarkBorder : EVColors.LightBorder)
            : _borderColor;

        return (resolvedTrack, resolvedBar, resolvedText, resolvedBorder);
    }

    private static Color GetContrastingTextColor(Color bg)
    {
        double luminance = (0.299 * bg.R + 0.587 * bg.G + 0.114 * bg.B) / 255.0;
        return luminance > 0.55 ? Color.FromArgb(24, 24, 27) : Color.White;
    }

    private void ApplyThemeVisuals()
    {
        (Color track, _, Color text, _) = ResolveColors();
        BackColor = _progressStyle == EVProgressStyle.Spinner ? Color.Transparent : track;
        ForeColor = text;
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