using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace EV.Controls.Controls;

public class EVForm : Form
{
    private const int WM_NCHITTEST = 0x0084;
    private const int HTCLIENT = 1;
    private const int HTCAPTION = 2;
    private const int HTLEFT = 10;
    private const int HTRIGHT = 11;
    private const int HTTOP = 12;
    private const int HTTOPLEFT = 13;
    private const int HTTOPRIGHT = 14;
    private const int HTBOTTOM = 15;
    private const int HTBOTTOMLEFT = 16;
    private const int HTBOTTOMRIGHT = 17;

    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWCP_DEFAULT = 0;
    private const int DWMWCP_DONOTROUND = 1;
    private const int DWMWCP_ROUND = 2;
    private const int DWMWCP_ROUNDSMALL = 3;

    private const int CaptionButtonWidth = 42;
    private const int ResizeBorderSize = 6;

    private EVThemeMode _themeMode = EVThemeMode.Light;
    private EVControlSize _controlSize = EVControlSize.Medium;
    private EVTitleAlignment _titleAlignment = EVTitleAlignment.Left;

    private bool _autoApplyThemeToChildren = true;
    private bool _draggableHeader = true;
    private bool _resizableWhenBorderless = true;
    private bool _showBorder = false;
    private bool _showCaptionButtons = true;
    private bool _showHeaderIcon = true;
    private bool _showHeaderDivider = true;

    private int _headerHeight = 0;
    private int _borderRadius = 0;
    private int _borderThickness = 1;
    private Point _titleOffset = Point.Empty;

    private Image? _headerImage;

    private int _hoveredCaptionButton = -1; // 0 = Min, 1 = Max/Restore, 2 = Close
    private int _pressedCaptionButton = -1;

    private bool _isDraggingFromMaximized;
    private Point _dragStartScreen;
    private Size _restoreSizeBeforeDrag;
    private double _restoreWidthRatio = 0.5;

    // Color.Empty = tự Resolve theo ThemeMode + EVColors
    private Color _fillColor = Color.Empty;
    private Color _textColor = Color.Empty;
    private Color _borderColor = Color.Empty;
    private Color _accentColor = Color.Empty;
    private Color _headerFillColor = Color.Empty;

    public EVForm()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        ApplyThemeVisuals();
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private float DpiScale => DeviceDpi > 0 ? DeviceDpi / 96f : 1f;
    private int ScaledHeaderHeight => (int)Math.Round(_headerHeight * DpiScale);
    private int ScaledCaptionButtonWidth => (int)Math.Round(CaptionButtonWidth * DpiScale);
    private int ScaledResizeBorder => Math.Max(4, (int)Math.Round(ResizeBorderSize * DpiScale));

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

            if (_autoApplyThemeToChildren)
            {
                ApplyThemeToChildren(Controls, _themeMode);
            }

            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Kích thước tổng thể cho form và padding mặc định.")]
    [DefaultValue(EVControlSize.Medium)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVControlSize ControlSize
    {
        get => _controlSize;
        set
        {
            _controlSize = value;
            UpdateSizeDefaults();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Tự động áp dụng ThemeMode cho các control con khi đổi ThemeMode của Form.")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool AutoApplyThemeToChildren
    {
        get => _autoApplyThemeToChildren;
        set => _autoApplyThemeToChildren = value;
    }

    [Category("EV Appearance")]
    [Description("Chiều cao vùng thanh tiêu đề tự vẽ (0 = không vẽ header riêng).")]
    [DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int HeaderHeight
    {
        get => _headerHeight;
        set
        {
            _headerHeight = Math.Max(0, value);
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Cho phép kéo di chuyển form bằng vùng thanh tiêu đề tự vẽ.")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool DraggableHeader
    {
        get => _draggableHeader;
        set => _draggableHeader = value;
    }

    [Category("EV Appearance")]
    [Description("Cho phép kéo giãn kích thước form ở 4 cạnh và 4 góc khi FormBorderStyle = None.")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ResizableWhenBorderless
    {
        get => _resizableWhenBorderless;
        set => _resizableWhenBorderless = value;
    }

    [Category("EV Appearance")]
    [Description("Kiểu căn lề tiêu đề trên thanh header tự vẽ.")]
    [DefaultValue(EVTitleAlignment.Left)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public EVTitleAlignment TitleAlignment
    {
        get => _titleAlignment;
        set
        {
            _titleAlignment = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Độ dịch vị trí chữ tiêu đề (X, Y) trên thanh header tự vẽ.")]
    [DefaultValue(typeof(Point), "0, 0")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Point TitleOffset
    {
        get => _titleOffset;
        set
        {
            _titleOffset = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Hiển thị icon/ảnh trên thanh tiêu đề tự vẽ (ưu tiên HeaderImage, sau đó dùng Icon của Form).")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowHeaderIcon
    {
        get => _showHeaderIcon;
        set
        {
            _showHeaderIcon = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Ảnh hiển thị trên thanh tiêu đề tự vẽ (hỗ trợ PNG, JPG, BMP, GIF, ICO). Để trống để dùng Icon của Form.")]
    [DefaultValue(null)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Image? HeaderImage
    {
        get => _headerImage;
        set
        {
            _headerImage = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Hiển thị đường phân cách mảnh dưới thanh tiêu đề tự vẽ.")]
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
    [Description("Hiển thị cụm nút điều khiển (Thu nhỏ, Phóng to, Đóng) theo ControlBox/MinimizeBox/MaximizeBox của Form.")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowCaptionButtons
    {
        get => _showCaptionButtons;
        set
        {
            _showCaptionButtons = value;
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Bán kính bo góc của form (khi FormBorderStyle = None).")]
    [DefaultValue(0)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int BorderRadius
    {
        get => _borderRadius;
        set
        {
            _borderRadius = Math.Max(0, value);
            UpdateFormRegion();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Hiển thị đường viền quanh form.")]
    [DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowBorder
    {
        get => _showBorder;
        set
        {
            _showBorder = value;
            UpdateFormRegion();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Độ dày đường viền của form.")]
    [DefaultValue(1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int BorderThickness
    {
        get => _borderThickness;
        set
        {
            _borderThickness = Math.Clamp(value, 1, 8);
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

    // =========================
    // EV COLORS (EMPTY = AUTO)
    // =========================

    [Category("EV Colors")]
    [Description("Màu nền chính của form. Để trống (Empty) để tự dùng theo ThemeMode.")]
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
    [Description("Màu chữ mặc định của form. Để trống (Empty) để tự dùng theo ThemeMode.")]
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
    [Description("Màu viền của form. Để trống (Empty) để tự dùng theo ThemeMode.")]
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
    [Description("Màu nhấn (accent) cho các thành phần tùy chỉnh. Để trống để dùng EVColors.Primary.")]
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
    [Description("Màu nền thanh tiêu đề tự vẽ. Để trống để dùng AccentColor hoặc EVColors.Primary.")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HeaderFillColor
    {
        get => _headerFillColor;
        set
        {
            _headerFillColor = value;
            Invalidate();
        }
    }

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool ShouldSerializeBackColor() => false;

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool ShouldSerializeForeColor() => false;

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool ShouldSerializePadding() => false;

    // =========================
    // THEME PROPAGATION
    // =========================

    public void SetThemeRecursive(EVThemeMode themeMode)
    {
        ThemeMode = themeMode;
        ApplyThemeToChildren(Controls, themeMode);
    }

    private static void ApplyThemeToChildren(Control.ControlCollection controls, EVThemeMode themeMode)
    {
        foreach (Control child in controls)
        {
            switch (child)
            {
                case EVButton btn:
                    btn.ThemeMode = themeMode;
                    break;
                case EVTextBox txt:
                    txt.ThemeMode = themeMode;
                    break;
                case EVCheckBox chk:
                    chk.ThemeMode = themeMode;
                    break;
                case EVRadioButton rdo:
                    rdo.ThemeMode = themeMode;
                    break;
                case EVToggleSwitch sw:
                    sw.ThemeMode = themeMode;
                    break;
                case EVPanel pnl:
                    pnl.ThemeMode = themeMode;
                    break;
            }

            if (child.HasChildren)
            {
                ApplyThemeToChildren(child.Controls, themeMode);
            }
        }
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
            object? val = key?.GetValue("AppsUseLightTheme");
            if (val is int intVal)
                return intVal == 0;
        }
        catch
        {
            // Bỏ qua nếu không đọc được registry
        }

        return false;
    }

    private (Color backColor, Color foreColor, Color borderColor, Color headerColor) ResolveColors()
    {
        bool dark = IsDarkThemeActive();

        Color resolvedBack = _fillColor.IsEmpty
            ? (dark ? EVColors.DarkBackground : EVColors.LightBackground)
            : _fillColor;

        Color resolvedFore = _textColor.IsEmpty
            ? (dark ? EVColors.DarkText : EVColors.LightText)
            : _textColor;

        Color resolvedBorder = _borderColor.IsEmpty
            ? (dark ? EVColors.DarkBorder : EVColors.LightBorder)
            : _borderColor;

        Color accent = _accentColor.IsEmpty ? EVColors.Primary : _accentColor;
        Color resolvedHeader = _headerFillColor.IsEmpty ? accent : _headerFillColor;

        return (resolvedBack, resolvedFore, resolvedBorder, resolvedHeader);
    }

    private static Color GetContrastingTextColor(Color bg)
    {
        double luminance = (0.299 * bg.R + 0.587 * bg.G + 0.114 * bg.B) / 255.0;
        return luminance > 0.55 ? Color.FromArgb(24, 24, 27) : Color.White;
    }

    private void ApplyThemeVisuals()
    {
        (Color back, Color fore, _, _) = ResolveColors();
        BackColor = back;
        ForeColor = fore;
    }

    private void UpdateSizeDefaults()
    {
        Padding = _controlSize switch
        {
            EVControlSize.Small => new Padding(12),
            EVControlSize.Large => new Padding(20),
            _ => new Padding(16)
        };
    }

    // =========================
    // REGION, CAPTION & INTERACTION
    // =========================

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdateFormRegion();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateFormRegion();
        Invalidate();
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (_autoApplyThemeToChildren && e.Control != null)
        {
            ApplyThemeToChildren(new Control.ControlCollection(this), _themeMode);
        }
    }

    private void UpdateFormRegion()
    {
        if (FormBorderStyle != FormBorderStyle.None || WindowState == FormWindowState.Maximized || _borderRadius <= 0)
        {
            if (Region != null)
            {
                Region.Dispose();
                Region = null;
            }

            if (!DesignMode && IsHandleCreated && OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
            {
                try
                {
                    int pref = DWMWCP_DEFAULT;
                    IntPtr hwnd = Handle;
                    _ = DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(int));
                }
                catch
                {
                    // Bỏ qua nếu hệ thống không hỗ trợ DWM
                }
            }
            return;
        }

        // Bo góc mượt qua DWM trên Windows 11+ khi không tự vẽ viền cứng
        if (!DesignMode && IsHandleCreated && !_showBorder && OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
        {
            try
            {
                if (Region != null)
                {
                    Region.Dispose();
                    Region = null;
                }

                int pref = _borderRadius <= 6 ? DWMWCP_ROUNDSMALL : DWMWCP_ROUND;
                IntPtr hwnd = Handle;
                int hr = DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(int));
                if (hr == 0)
                    return;
            }
            catch
            {
                // Fallback xuống Region bên dưới nếu OS/driver không hỗ trợ
            }
        }

        // Fallback cho Windows 10/cũ hơn hoặc khi bật ShowBorder
        if (Width > 2 && Height > 2)
        {
            using GraphicsPath path = CreateRoundedPath(new RectangleF(0, 0, Width, Height), _borderRadius);
            Region = new Region(path);
        }
    }

    private bool HasHeaderVisualIcon()
    {
        if (!_showHeaderIcon || !ShowIcon || ScaledHeaderHeight <= 0)
            return false;

        return _headerImage != null || Icon != null;
    }

    private List<(int kind, Rectangle bounds)> GetCaptionButtons()
    {
        var result = new List<(int kind, Rectangle bounds)>();
        int h = Math.Min(ScaledHeaderHeight, ClientSize.Height);
        if (!_showCaptionButtons || !ControlBox || h <= 0)
            return result;

        int btnW = ScaledCaptionButtonWidth;
        var activeKinds = new List<int>(3);

        if (MinimizeBox) activeKinds.Add(0);
        if (MaximizeBox) activeKinds.Add(1);
        activeKinds.Add(2);

        int totalWidth = activeKinds.Count * btnW;
        int startX = ClientSize.Width - totalWidth;

        for (int i = 0; i < activeKinds.Count; i++)
        {
            Rectangle rect = new Rectangle(startX + i * btnW, 0, btnW, h);
            result.Add((activeKinds[i], rect));
        }

        return result;
    }

    private int HitTestCaptionButton(Point clientPoint)
    {
        foreach (var (kind, bounds) in GetCaptionButtons())
        {
            if (bounds.Contains(clientPoint))
                return kind;
        }
        return -1;
    }

    private void ExecuteCaptionAction(int kind)
    {
        switch (kind)
        {
            case 0:
                if (MinimizeBox)
                    WindowState = FormWindowState.Minimized;
                break;
            case 1:
                if (MaximizeBox)
                    WindowState = WindowState == FormWindowState.Maximized
                        ? FormWindowState.Normal
                        : FormWindowState.Maximized;
                break;
            case 2:
                if (ControlBox)
                    Close();
                break;
        }
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);

        int h = Math.Min(ScaledHeaderHeight, ClientSize.Height);
        if (DesignMode || e.Button != MouseButtons.Left || h <= 0 || !ControlBox || !MaximizeBox)
            return;

        if (e.Y <= h && HitTestCaptionButton(e.Location) == -1)
        {
            WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);

        int h = Math.Min(ScaledHeaderHeight, ClientSize.Height);
        if (e.Button == MouseButtons.Left && h > 0)
        {
            if (_showCaptionButtons)
            {
                int hit = HitTestCaptionButton(e.Location);
                if (hit != -1)
                {
                    _pressedCaptionButton = hit;
                    Invalidate(new Rectangle(0, 0, ClientSize.Width, h));
                    return;
                }
            }

            if (!DesignMode && _draggableHeader && e.Y <= h && WindowState == FormWindowState.Maximized)
            {
                _isDraggingFromMaximized = true;
                _dragStartScreen = PointToScreen(e.Location);
                _restoreWidthRatio = ClientSize.Width > 0
                    ? Math.Clamp((double)e.X / ClientSize.Width, 0.1, 0.9)
                    : 0.5;
                _restoreSizeBeforeDrag = RestoreBounds.Size.IsEmpty ? MinimumSize : RestoreBounds.Size;
            }
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        int h = Math.Min(ScaledHeaderHeight, ClientSize.Height);
        if (h <= 0)
            return;

        if (_isDraggingFromMaximized && (e.Button & MouseButtons.Left) == MouseButtons.Left)
        {
            Point currentScreen = PointToScreen(e.Location);
            int dx = Math.Abs(currentScreen.X - _dragStartScreen.X);
            int dy = Math.Abs(currentScreen.Y - _dragStartScreen.Y);

            if (dx > 6 || dy > 6)
            {
                _isDraggingFromMaximized = false;
                WindowState = FormWindowState.Normal;

                int targetWidth = Math.Max(MinimumSize.Width, _restoreSizeBeforeDrag.Width);
                int targetHeight = Math.Max(MinimumSize.Height, _restoreSizeBeforeDrag.Height);
                Size = new Size(targetWidth, targetHeight);

                int offsetX = (int)(Width * _restoreWidthRatio);
                Location = new Point(currentScreen.X - offsetX, currentScreen.Y - Math.Min(e.Y, h / 2));
            }
            return;
        }

        if (_showCaptionButtons)
        {
            int hit = HitTestCaptionButton(e.Location);
            if (hit != _hoveredCaptionButton)
            {
                _hoveredCaptionButton = hit;
                Invalidate(new Rectangle(0, 0, ClientSize.Width, h));
            }
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _isDraggingFromMaximized = false;

        if (e.Button == MouseButtons.Left && _pressedCaptionButton != -1)
        {
            int releasedOn = HitTestCaptionButton(e.Location);
            int action = _pressedCaptionButton;
            _pressedCaptionButton = -1;
            _hoveredCaptionButton = releasedOn;

            if (!DesignMode && releasedOn == action)
            {
                ExecuteCaptionAction(action);
            }

            Invalidate();
            base.OnMouseUp(e);
            return;
        }

        base.OnMouseUp(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoveredCaptionButton != -1 || _pressedCaptionButton != -1)
        {
            _hoveredCaptionButton = -1;
            _pressedCaptionButton = -1;
            Invalidate();
        }
    }

    protected override void WndProc(ref Message m)
    {
        int h = ScaledHeaderHeight;

        if (!DesignMode &&
            m.Msg == WM_NCHITTEST &&
            FormBorderStyle == FormBorderStyle.None &&
            _resizableWhenBorderless &&
            WindowState == FormWindowState.Normal)
        {
            base.WndProc(ref m);

            Point screenPoint = new Point(m.LParam.ToInt32());
            Point clientPoint = PointToClient(screenPoint);

            int b = ScaledResizeBorder;
            bool left = clientPoint.X >= 0 && clientPoint.X < b;
            bool right = clientPoint.X <= ClientSize.Width && clientPoint.X > ClientSize.Width - b;
            bool top = clientPoint.Y >= 0 && clientPoint.Y < b;
            bool bottom = clientPoint.Y <= ClientSize.Height && clientPoint.Y > ClientSize.Height - b;

            if (top && left) { m.Result = (IntPtr)HTTOPLEFT; return; }
            if (top && right) { m.Result = (IntPtr)HTTOPRIGHT; return; }
            if (bottom && left) { m.Result = (IntPtr)HTBOTTOMLEFT; return; }
            if (bottom && right) { m.Result = (IntPtr)HTBOTTOMRIGHT; return; }
            if (left) { m.Result = (IntPtr)HTLEFT; return; }
            if (right) { m.Result = (IntPtr)HTRIGHT; return; }
            if (top) { m.Result = (IntPtr)HTTOP; return; }
            if (bottom) { m.Result = (IntPtr)HTBOTTOM; return; }

            if (m.Result.ToInt32() == HTCLIENT &&
                _draggableHeader &&
                h > 0 &&
                clientPoint.Y <= h &&
                HitTestCaptionButton(clientPoint) == -1)
            {
                m.Result = (IntPtr)HTCAPTION;
            }
            return;
        }

        base.WndProc(ref m);

        if (!DesignMode &&
            m.Msg == WM_NCHITTEST &&
            m.Result.ToInt32() == HTCLIENT &&
            _draggableHeader &&
            h > 0 &&
            WindowState == FormWindowState.Normal)
        {
            Point screenPoint = new Point(m.LParam.ToInt32());
            Point clientPoint = PointToClient(screenPoint);

            if (clientPoint.Y >= 0 && clientPoint.Y <= h && HitTestCaptionButton(clientPoint) == -1)
            {
                m.Result = (IntPtr)HTCAPTION;
            }
        }
    }

    // =========================
    // PAINT
    // =========================

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        (Color backColor, _, Color borderColor, Color headerBackColor) = ResolveColors();

        using SolidBrush bgBrush = new SolidBrush(backColor);
        e.Graphics.FillRectangle(bgBrush, ClientRectangle);

        int h = Math.Min(ScaledHeaderHeight, ClientSize.Height);
        if (h > 0)
        {
            using SolidBrush headerBrush = new SolidBrush(headerBackColor);
            e.Graphics.FillRectangle(headerBrush, 0, 0, ClientSize.Width, h);

            var captionButtons = GetCaptionButtons();
            int buttonsWidth = captionButtons.Count * ScaledCaptionButtonWidth;

            int leftCursor = (int)Math.Round(12 * DpiScale);
            if (HasHeaderVisualIcon())
            {
                int maxSize = Math.Clamp(h - (int)Math.Round(12 * DpiScale), 16, (int)Math.Round(24 * DpiScale));

                if (_headerImage != null)
                {
                    float ratio = Math.Min((float)maxSize / _headerImage.Width, (float)maxSize / _headerImage.Height);
                    int drawW = Math.Max(1, (int)Math.Round(_headerImage.Width * ratio));
                    int drawH = Math.Max(1, (int)Math.Round(_headerImage.Height * ratio));
                    int drawY = (h - drawH) / 2;
                    Rectangle destRect = new Rectangle(leftCursor, drawY, drawW, drawH);

                    var prevInterp = e.Graphics.InterpolationMode;
                    var prevPixel = e.Graphics.PixelOffsetMode;

                    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;

                    e.Graphics.DrawImage(_headerImage, destRect);

                    e.Graphics.InterpolationMode = prevInterp;
                    e.Graphics.PixelOffsetMode = prevPixel;

                    leftCursor += drawW + (int)Math.Round(8 * DpiScale);
                }
                else if (Icon != null)
                {
                    int iconSize = Math.Clamp(h - (int)Math.Round(14 * DpiScale), 16, (int)Math.Round(22 * DpiScale));
                    int iconY = (h - iconSize) / 2;
                    Rectangle iconRect = new Rectangle(leftCursor, iconY, iconSize, iconSize);
                    e.Graphics.DrawIcon(Icon, iconRect);
                    leftCursor += iconSize + (int)Math.Round(8 * DpiScale);
                }
            }

            Color titleTextColor = GetContrastingTextColor(headerBackColor);

            if (!string.IsNullOrWhiteSpace(Text))
            {
                int rightMargin = (int)Math.Round(10 * DpiScale) + buttonsWidth;
                int usableWidth = Math.Max(20, ClientSize.Width - leftCursor - rightMargin);

                Rectangle titleRect = new Rectangle(
                    leftCursor + _titleOffset.X,
                    _titleOffset.Y,
                    usableWidth,
                    Math.Max(16, h));

                TextFormatFlags alignFlag = _titleAlignment switch
                {
                    EVTitleAlignment.Center => TextFormatFlags.HorizontalCenter,
                    EVTitleAlignment.Right => TextFormatFlags.Right,
                    _ => TextFormatFlags.Left
                };

                TextFormatFlags flags = TextFormatFlags.VerticalCenter |
                                        TextFormatFlags.SingleLine |
                                        TextFormatFlags.EndEllipsis |
                                        TextFormatFlags.NoPrefix |
                                        alignFlag;

                using Font titleFont = new Font(Font.FontFamily, Font.Size + 1F, FontStyle.Bold);
                TextRenderer.DrawText(e.Graphics, Text, titleFont, titleRect, titleTextColor, flags);
            }

            foreach (var (kind, rect) in captionButtons)
            {
                bool isHovered = _hoveredCaptionButton == kind;
                bool isPressed = _pressedCaptionButton == kind;

                if (kind == 2 && (isHovered || isPressed))
                {
                    using SolidBrush closeBrush = new SolidBrush(isPressed
                        ? Color.FromArgb(185, 28, 28)
                        : Color.FromArgb(220, 38, 38));
                    e.Graphics.FillRectangle(closeBrush, rect);
                }
                else if (isHovered || isPressed)
                {
                    Color hoverOverlay = titleTextColor == Color.White
                        ? Color.FromArgb(isPressed ? 55 : 32, 255, 255, 255)
                        : Color.FromArgb(isPressed ? 35 : 18, 0, 0, 0);
                    using SolidBrush hoverBrush = new SolidBrush(hoverOverlay);
                    e.Graphics.FillRectangle(hoverBrush, rect);
                }

                Color glyphColor = (kind == 2 && (isHovered || isPressed)) ? Color.White : titleTextColor;
                using Pen glyphPen = new Pen(glyphColor, 1.4F * DpiScale);

                float cx = rect.X + rect.Width / 2F;
                float cy = rect.Y + rect.Height / 2F;
                float s = DpiScale;

                if (kind == 0)
                {
                    e.Graphics.DrawLine(glyphPen, cx - 5F * s, cy, cx + 5F * s, cy);
                }
                else if (kind == 1)
                {
                    if (WindowState == FormWindowState.Maximized)
                    {
                        e.Graphics.DrawRectangle(glyphPen, cx - 3F * s, cy - 5F * s, 7F * s, 7F * s);
                        using SolidBrush maskBrush = new SolidBrush(headerBackColor);
                        e.Graphics.FillRectangle(maskBrush, cx - 5F * s, cy - 3F * s, 7F * s, 7F * s);
                        e.Graphics.DrawRectangle(glyphPen, cx - 5F * s, cy - 3F * s, 7F * s, 7F * s);
                    }
                    else
                    {
                        e.Graphics.DrawRectangle(glyphPen, cx - 4.5F * s, cy - 4.5F * s, 9F * s, 9F * s);
                    }
                }
                else if (kind == 2)
                {
                    e.Graphics.DrawLine(glyphPen, cx - 4.5F * s, cy - 4.5F * s, cx + 4.5F * s, cy + 4.5F);
                    e.Graphics.DrawLine(glyphPen, cx + 4.5F * s, cy - 4.5F * s, cx - 4.5F * s, cy + 4.5F);
                }
            }

            if (_showHeaderDivider && h < ClientSize.Height)
            {
                Color dividerColor = titleTextColor == Color.White
                    ? Color.FromArgb(45, 255, 255, 255)
                    : Color.FromArgb(25, 0, 0, 0);
                using Pen dividerPen = new Pen(dividerColor, 1F);
                e.Graphics.DrawLine(dividerPen, 0, h - 1, ClientSize.Width, h - 1);
            }
        }

        if (_showBorder)
        {
            float half = _borderThickness / 2F;
            RectangleF borderRect = new RectangleF(
                half,
                half,
                Math.Max(1F, ClientSize.Width - _borderThickness),
                Math.Max(1F, ClientSize.Height - _borderThickness));

            using Pen borderPen = new Pen(borderColor, _borderThickness);
            if (FormBorderStyle == FormBorderStyle.None && _borderRadius > 0 && WindowState != FormWindowState.Maximized)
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