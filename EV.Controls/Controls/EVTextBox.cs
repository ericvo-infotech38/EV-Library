using EV.Controls.Enums;
using EV.Controls.Themes;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace EV.Controls.Controls;

/// <summary>
/// Enterprise text input control for EV-Library.
/// Supports Light/Dark themes, labels, helper/error captions and design-time properties.
/// </summary>
[DefaultEvent(nameof(TextChanged))]
[DefaultProperty(nameof(Text))]
public class EVTextBox : UserControl
{
    // Do not make this readonly. WinForms may call virtual members from the base
    // constructor before this field has been initialized.
    private TextBox? _innerTextBox;

    private EVControlSize _controlSize = EVControlSize.Medium;
    private EVThemeMode _themeMode = EVThemeMode.Light;
    private EVLabelPosition _labelPosition = EVLabelPosition.Top;

    private string _labelText = string.Empty;
    private string _placeholderText = string.Empty;
    private string _helperText = string.Empty;
    private string _errorText = string.Empty;

    private int _borderRadius = 8;
    private int _labelWidth = 100;
    private int _inputPaddingX = 10;
    private int _inputOffsetX;
    private int _inputOffsetY;
    private int _labelOffsetX;
    private int _labelOffsetY;
    private int _captionOffsetX;
    private int _captionOffsetY;

    private bool _isFocused;

    private float _inputFontSize = 9.5F;
    private float _labelFontSize = 9F;
    private float _placeholderFontSize = 9.5F;
    private float _captionFontSize = 8.25F;

    private string _fontFamily = "Segoe UI";
    private FontStyle _inputFontStyle = FontStyle.Regular;
    private FontStyle _labelFontStyle = FontStyle.Bold;
    private FontStyle _placeholderFontStyle = FontStyle.Regular;
    private FontStyle _captionFontStyle = FontStyle.Regular;

    // Color.Empty means use the selected theme's default.
    private Color _fillColor = Color.Empty;
    private Color _textColor = Color.Empty;
    private Color _borderColor = Color.Empty;
    private Color _labelColor = Color.Empty;
    private Color _placeholderColor = Color.Empty;
    private Color _helperTextColor = Color.Empty;
    private Color _errorTextColor = Color.Empty;

    public EVTextBox()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        BackColor = Color.Transparent;
        MinimumSize = new Size(100, 32);
        Size = new Size(240, 72);

        // Use a private child TextBox. The public Text property below safely
        // falls back to the base property during early construction.
        _innerTextBox = new TextBox
        {
            BorderStyle = BorderStyle.None,
            Font = CreateInputFont(),
            Text = base.Text
        };

        _innerTextBox.TextChanged += InnerTextBox_TextChanged;
        _innerTextBox.GotFocus += (_, _) =>
        {
            _isFocused = true;
            UpdateInnerTextBoxColors();
            Invalidate();
        };
        _innerTextBox.LostFocus += (_, _) =>
        {
            _isFocused = false;
            UpdateInnerTextBoxColors();
            Invalidate();
        };

        Controls.Add(_innerTextBox);
        UpdateLayout();
        UpdateInnerTextBoxColors();
    }

    private void InnerTextBox_TextChanged(object? sender, EventArgs e)
    {
        Invalidate();
        OnTextChanged(EventArgs.Empty);
    }

    /// <summary>The text displayed in the input.</summary>
    [Category("EV Appearance")]
    [Description("Nội dung văn bản trong ô nhập.")]
    [Browsable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override string Text
    {
        get => _innerTextBox is null ? base.Text : _innerTextBox.Text;
        set
        {
            string newValue = value ?? string.Empty;
            if (_innerTextBox is null)
            {
                base.Text = newValue;
                return;
            }

            if (_innerTextBox.Text != newValue)
                _innerTextBox.Text = newValue;

            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [Description("Nhãn mô tả cho ô nhập.")]
    [DefaultValue("")]
    public string LabelText
    {
        get => _labelText;
        set { _labelText = value ?? string.Empty; UpdateLayout(); Invalidate(); }
    }

    [Category("EV Appearance")]
    [Description("Vị trí hiển thị nhãn.")]
    [DefaultValue(EVLabelPosition.Top)]
    public EVLabelPosition LabelPosition
    {
        get => _labelPosition;
        set { _labelPosition = value; UpdateLayout(); Invalidate(); }
    }

    [Category("EV Appearance")]
    [Description("Chiều rộng cột nhãn khi nhãn nằm bên trái hoặc bên phải.")]
    [DefaultValue(100)]
    public int LabelWidth
    {
        get => _labelWidth;
        set { _labelWidth = Math.Max(40, value); UpdateLayout(); Invalidate(); }
    }

    [Category("EV Appearance")]
    [Description("Văn bản gợi ý khi ô nhập trống.")]
    [DefaultValue("")]
    public string PlaceholderText
    {
        get => _placeholderText;
        set { _placeholderText = value ?? string.Empty; UpdateNativePlaceholder(); Invalidate(); }
    }

    [Category("EV Appearance")]
    [Description("Văn bản hướng dẫn bên dưới ô nhập.")]
    [DefaultValue("")]
    public string HelperText
    {
        get => _helperText;
        set { _helperText = value ?? string.Empty; UpdateLayout(); Invalidate(); }
    }

    [Category("EV Appearance")]
    [Description("Thông báo lỗi. Khi có giá trị sẽ ưu tiên hiển thị thay HelperText.")]
    [DefaultValue("")]
    public string ErrorText
    {
        get => _errorText;
        set { _errorText = value ?? string.Empty; UpdateLayout(); UpdateInnerTextBoxColors(); Invalidate(); }
    }

    [Category("EV Appearance")]
    [Description("Ký tự ẩn mật khẩu. Đặt '\\0' để hiển thị bình thường.")]
    [DefaultValue('\0')]
    public char PasswordChar
    {
        get => _innerTextBox?.PasswordChar ?? '\0';
        set { if (_innerTextBox is not null) _innerTextBox.PasswordChar = value; Invalidate(); }
    }

    [Category("EV Appearance")]
    [Description("Kích thước chiều cao ô nhập.")]
    [DefaultValue(EVControlSize.Medium)]
    public EVControlSize ControlSize
    {
        get => _controlSize;
        set { _controlSize = value; UpdateFontForSize(); UpdateLayout(); Invalidate(); }
    }

    [Category("EV Appearance")]
    [Description("Chế độ giao diện sáng hoặc tối.")]
    [DefaultValue(EVThemeMode.Light)]
    public EVThemeMode ThemeMode
    {
        get => _themeMode;
        set { _themeMode = value; UpdateInnerTextBoxColors(); Invalidate(); }
    }

    [Category("EV Appearance")]
    [Description("Độ bo góc của ô nhập.")]
    [DefaultValue(8)]
    public int BorderRadius
    {
        get => _borderRadius;
        set { _borderRadius = Math.Max(0, value); Invalidate(); }
    }

    [Category("EV Typography")]
    [Description("Tên font dùng cho control.")]
    [DefaultValue("Segoe UI")]
    public string FontFamily
    {
        get => _fontFamily;
        set
        {
            _fontFamily = string.IsNullOrWhiteSpace(value) ? "Segoe UI" : value;
            UpdateFonts();
            Invalidate();
        }
    }

    [Category("EV Typography")]
    [Description("Cỡ chữ nội dung nhập.")]
    [DefaultValue(9.5F)]
    public float InputFontSize
    {
        get => _inputFontSize;
        set { _inputFontSize = Math.Max(6F, value); UpdateFonts(); UpdateLayout(); Invalidate(); }
    }

    [Category("EV Typography")]
    [Description("Kiểu chữ nội dung nhập.")]
    [DefaultValue(FontStyle.Regular)]
    public FontStyle InputFontStyle
    {
        get => _inputFontStyle;
        set { _inputFontStyle = value; UpdateFonts(); Invalidate(); }
    }

    [Category("EV Label")]
    [Description("Cỡ chữ của Label.")]
    [DefaultValue(9F)]
    public float LabelFontSize
    {
        get => _labelFontSize;
        set { _labelFontSize = Math.Max(6F, value); Invalidate(); }
    }

    [Category("EV Label")]
    [Description("Kiểu chữ của Label.")]
    [DefaultValue(FontStyle.Bold)]
    public FontStyle LabelFontStyle
    {
        get => _labelFontStyle;
        set { _labelFontStyle = value; Invalidate(); }
    }

    [Category("EV Label")]
    [Description("Màu chữ Label. Color.Empty = tự động theo Theme.")]
    [DefaultValue(typeof(Color), "")]
    public Color LabelColor
    {
        get => _labelColor;
        set { _labelColor = value; Invalidate(); }
    }

    [Category("EV Label")]
    [Description("Dịch vị trí Label theo trục X.")]
    [DefaultValue(0)]
    public int LabelOffsetX
    {
        get => _labelOffsetX;
        set { _labelOffsetX = value; Invalidate(); }
    }

    [Category("EV Label")]
    [Description("Dịch vị trí Label theo trục Y.")]
    [DefaultValue(0)]
    public int LabelOffsetY
    {
        get => _labelOffsetY;
        set { _labelOffsetY = value; Invalidate(); }
    }

    [Category("EV Placeholder")]
    [Description("Cỡ chữ Placeholder.")]
    [DefaultValue(9.5F)]
    public float PlaceholderFontSize
    {
        get => _placeholderFontSize;
        set { _placeholderFontSize = Math.Max(6F, value); Invalidate(); }
    }

    [Category("EV Placeholder")]
    [Description("Kiểu chữ Placeholder.")]
    [DefaultValue(FontStyle.Regular)]
    public FontStyle PlaceholderFontStyle
    {
        get => _placeholderFontStyle;
        set { _placeholderFontStyle = value; Invalidate(); }
    }

    [Category("EV Placeholder")]
    [Description("Màu Placeholder. Color.Empty = tự động theo Theme.")]
    [DefaultValue(typeof(Color), "")]
    public Color PlaceholderColor
    {
        get => _placeholderColor;
        set { _placeholderColor = value; Invalidate(); }
    }

    [Category("EV Caption")]
    [Description("Cỡ chữ của HelperText và ErrorText.")]
    [DefaultValue(8.25F)]
    public float CaptionFontSize
    {
        get => _captionFontSize;
        set { _captionFontSize = Math.Max(6F, value); Invalidate(); }
    }

    [Category("EV Caption")]
    [Description("Kiểu chữ của HelperText và ErrorText.")]
    [DefaultValue(FontStyle.Regular)]
    public FontStyle CaptionFontStyle
    {
        get => _captionFontStyle;
        set { _captionFontStyle = value; Invalidate(); }
    }

    [Category("EV Caption")]
    [Description("Màu HelperText. Color.Empty = tự động theo Theme.")]
    [DefaultValue(typeof(Color), "")]
    public Color HelperTextColor
    {
        get => _helperTextColor;
        set { _helperTextColor = value; Invalidate(); }
    }

    [Category("EV Caption")]
    [Description("Màu ErrorText. Color.Empty = tự động theo Theme.")]
    [DefaultValue(typeof(Color), "")]
    public Color ErrorTextColor
    {
        get => _errorTextColor;
        set { _errorTextColor = value; Invalidate(); }
    }

    [Category("EV Caption")]
    [Description("Dịch HelperText/ErrorText theo trục X.")]
    [DefaultValue(0)]
    public int CaptionOffsetX
    {
        get => _captionOffsetX;
        set { _captionOffsetX = value; Invalidate(); }
    }

    [Category("EV Caption")]
    [Description("Dịch HelperText/ErrorText theo trục Y.")]
    [DefaultValue(0)]
    public int CaptionOffsetY
    {
        get => _captionOffsetY;
        set { _captionOffsetY = value; Invalidate(); }
    }

    [Category("EV Layout")]
    [Description("Khoảng đệm ngang giữa viền input và nội dung.")]
    [DefaultValue(10)]
    public int InputPaddingX
    {
        get => _inputPaddingX;
        set { _inputPaddingX = Math.Max(0, value); UpdateLayout(); Invalidate(); }
    }

    [Category("EV Layout")]
    [Description("Dịch toàn bộ ô nhập theo trục X.")]
    [DefaultValue(0)]
    public int InputOffsetX
    {
        get => _inputOffsetX;
        set { _inputOffsetX = value; UpdateLayout(); Invalidate(); }
    }

    [Category("EV Layout")]
    [Description("Dịch toàn bộ ô nhập theo trục Y.")]
    [DefaultValue(0)]
    public int InputOffsetY
    {
        get => _inputOffsetY;
        set { _inputOffsetY = value; UpdateLayout(); Invalidate(); }
    }

    [Category("EV Colors")]
    [Description("Màu nền ô nhập. Color.Empty = tự động theo Theme.")]
    [DefaultValue(typeof(Color), "")]
    public Color FillColor
    {
        get => _fillColor;
        set { _fillColor = value; UpdateInnerTextBoxColors(); Invalidate(); }
    }

    [Category("EV Colors")]
    [Description("Màu chữ nội dung nhập. Color.Empty = tự động theo Theme.")]
    [DefaultValue(typeof(Color), "")]
    public Color TextColor
    {
        get => _textColor;
        set { _textColor = value; UpdateInnerTextBoxColors(); Invalidate(); }
    }

    [Category("EV Colors")]
    [Description("Màu viền. Color.Empty = tự động theo Theme và trạng thái.")]
    [DefaultValue(typeof(Color), "")]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [Category("EV Behavior")]
    [Description("Giới hạn số ký tự nhập. 0 = không giới hạn.")]
    [DefaultValue(0)]
    public int MaxLength
    {
        get => _innerTextBox?.MaxLength ?? 0;
        set { if (_innerTextBox is not null) _innerTextBox.MaxLength = Math.Max(0, value); }
    }

    [Category("EV Behavior")]
    [Description("Cho phép nhập nhiều dòng.")]
    [DefaultValue(false)]
    public bool Multiline
    {
        get => _innerTextBox?.Multiline ?? false;
        set { if (_innerTextBox is not null) { _innerTextBox.Multiline = value; UpdateLayout(); } }
    }

    [Category("EV Behavior")]
    [Description("Tự động chọn toàn bộ nội dung khi nhận focus.")]
    [DefaultValue(false)]
    public bool SelectAllOnFocus { get; set; }

    public bool ValidateValue(string requiredMessage = "Trường này không được để trống.")
    {
        if (string.IsNullOrWhiteSpace(Text))
        {
            ErrorText = requiredMessage;
            return false;
        }

        ErrorText = string.Empty;
        return true;
    }

    private int GetInputHeight() => _controlSize switch
    {
        EVControlSize.Small => 32,
        EVControlSize.Medium => 40,
        EVControlSize.Large => 44,
        _ => 40
    };

    private Rectangle GetInputBounds()
    {
        int inputHeight = GetInputHeight();
        bool hasLabel = !string.IsNullOrWhiteSpace(_labelText);

        int x = _inputOffsetX;
        int y = _inputOffsetY;
        int width = Math.Max(40, Width - 1);

        if (hasLabel)
        {
            switch (_labelPosition)
            {
                case EVLabelPosition.Top:
                    y += 20;
                    break;
                case EVLabelPosition.Bottom:
                    break;
                case EVLabelPosition.Left:
                    x += _labelWidth + 8;
                    width = Math.Max(40, Width - x - 1);
                    break;
                case EVLabelPosition.Right:
                    width = Math.Max(40, Width - _labelWidth - 9);
                    break;
            }
        }

        return new Rectangle(x, y, width, inputHeight);
    }

    private Rectangle GetLabelBounds(Rectangle inputRect)
    {
        Rectangle bounds = _labelPosition switch
        {
            EVLabelPosition.Top => new Rectangle(inputRect.X, 0, inputRect.Width, 18),
            EVLabelPosition.Bottom => new Rectangle(inputRect.X, inputRect.Bottom + 3, inputRect.Width, 18),
            EVLabelPosition.Left => new Rectangle(0, inputRect.Y, _labelWidth, inputRect.Height),
            EVLabelPosition.Right => new Rectangle(inputRect.Right + 8, inputRect.Y, _labelWidth, inputRect.Height),
            _ => new Rectangle(inputRect.X, 0, inputRect.Width, 18)
        };

        bounds.Offset(_labelOffsetX, _labelOffsetY);
        return bounds;
    }

    private Rectangle GetCaptionBounds(Rectangle inputRect)
    {
        bool hasCaption = !string.IsNullOrWhiteSpace(_errorText) ||
                          !string.IsNullOrWhiteSpace(_helperText);
        if (!hasCaption)
            return Rectangle.Empty;

        bool hasBottomLabel = !string.IsNullOrWhiteSpace(_labelText) &&
                              _labelPosition == EVLabelPosition.Bottom;

        int captionY = hasBottomLabel ? inputRect.Bottom + 23 : inputRect.Bottom + 4;
        return new Rectangle(inputRect.X, captionY, inputRect.Width,
            Math.Max(14, Height - captionY));
    }

    private void UpdateLayout()
    {
        if (IsDisposed || _innerTextBox is null || _innerTextBox.IsDisposed)
            return;

        Rectangle inputRect = GetInputBounds();
        int textHeight = Math.Max(14, Font.Height);
        int innerHeight = Math.Max(16, Math.Min(inputRect.Height - 4, textHeight + 2));
        int innerY = inputRect.Y + Math.Max(0, (inputRect.Height - innerHeight) / 2);

        _innerTextBox.Location = new Point(inputRect.X + _inputPaddingX, innerY);
        _innerTextBox.Size = new Size(
            Math.Max(20, inputRect.Width - (_inputPaddingX * 2)),
            innerHeight);
    }

    private Font CreateInputFont() =>
        new(_fontFamily, _inputFontSize, _inputFontStyle);

    private void UpdateFonts()
    {
        if (_innerTextBox is null || _innerTextBox.IsDisposed)
            return;

        Font newFont = CreateInputFont();
        Font oldFont = _innerTextBox.Font;
        _innerTextBox.Font = newFont;
        oldFont.Dispose();
    }

    private void UpdateFontForSize()
    {
        if (_controlSize == EVControlSize.Small)
            _inputFontSize = 9F;
        else if (_controlSize == EVControlSize.Medium)
            _inputFontSize = 9.5F;
        else
            _inputFontSize = 10F;

        UpdateFonts();
    }

    private void UpdateNativePlaceholder()
    {
        if (_innerTextBox is null || _innerTextBox.IsDisposed)
            return;

        // Native cue banner is supported by modern WinForms targets.
        _innerTextBox.PlaceholderText = _placeholderText;
    }

    private (Color fill, Color text, Color border, Color placeholder,
        Color label, Color caption) ResolveColors()
    {
        bool dark = _themeMode == EVThemeMode.Dark;

        Color defaultFill = dark ? EVColors.DarkBackground : EVColors.LightBackground;
        Color defaultText = dark ? EVColors.DarkText : EVColors.LightText;
        Color defaultBorder = _isFocused
            ? EVColors.Primary
            : (dark ? EVColors.DarkBorder : EVColors.LightBorder);

        if (!string.IsNullOrWhiteSpace(_errorText))
            defaultBorder = EVColors.Error;

        Color fill = _fillColor.IsEmpty ? defaultFill : _fillColor;
        Color text = _textColor.IsEmpty ? defaultText : _textColor;
        Color border = !_borderColor.IsEmpty ? _borderColor : defaultBorder;

        if (!Enabled)
        {
            fill = _fillColor.IsEmpty
                ? (dark ? EVColors.DarkBackground : Color.FromArgb(243, 244, 246))
                : fill;
            text = _textColor.IsEmpty
                ? (dark ? EVColors.DarkPlaceholder : EVColors.LightPlaceholder)
                : text;
            border = dark ? EVColors.DarkBorder : EVColors.LightBorder;
        }

        Color placeholder = _placeholderColor.IsEmpty
            ? (dark ? EVColors.DarkPlaceholder : EVColors.LightPlaceholder)
            : _placeholderColor;

        Color label = _labelColor.IsEmpty
            ? (dark ? EVColors.DarkText : EVColors.LightText)
            : _labelColor;

        Color caption = !string.IsNullOrWhiteSpace(_errorText)
            ? (_errorTextColor.IsEmpty ? EVColors.Error : _errorTextColor)
            : (_helperTextColor.IsEmpty
                ? (dark ? EVColors.DarkPlaceholder : EVColors.LightPlaceholder)
                : _helperTextColor);

        return (fill, text, border, placeholder, label, caption);
    }

    private void UpdateInnerTextBoxColors()
    {
        if (IsDisposed || _innerTextBox is null || _innerTextBox.IsDisposed)
            return;

        var colors = ResolveColors();
        _innerTextBox.BackColor = colors.fill;
        _innerTextBox.ForeColor = colors.text;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateLayout();
        Invalidate();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (_innerTextBox is null || _innerTextBox.IsDisposed)
            return;

        _innerTextBox.Enabled = Enabled;
        UpdateInnerTextBoxColors();
        Invalidate();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        UpdateLayout();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var colors = ResolveColors();
        Rectangle inputRect = GetInputBounds();

        if (!string.IsNullOrWhiteSpace(_labelText))
        {
            Rectangle labelRect = GetLabelBounds(inputRect);
            TextFormatFlags labelFlags = _labelPosition switch
            {
                EVLabelPosition.Left => TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis,
                EVLabelPosition.Right => TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis,
                _ => TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
            };

            using Font labelFont = new(_fontFamily, _labelFontSize, _labelFontStyle);
            TextRenderer.DrawText(e.Graphics, _labelText, labelFont,
                labelRect, colors.label, labelFlags);
        }

        using (GraphicsPath boxPath = CreateRoundedPath(inputRect, _borderRadius))
        using (SolidBrush fillBrush = new(colors.fill))
        using (Pen borderPen = new(colors.border, (_isFocused || !string.IsNullOrWhiteSpace(_errorText)) ? 1.5F : 1F))
        {
            e.Graphics.FillPath(fillBrush, boxPath);
            e.Graphics.DrawPath(borderPen, boxPath);
        }

        // TextBox.PlaceholderText displays the native cue banner. The custom
        // placeholder color remains available as a theme/design property.

        string captionText = !string.IsNullOrWhiteSpace(_errorText)
            ? _errorText
            : _helperText;

        if (!string.IsNullOrWhiteSpace(captionText))
        {
            Rectangle captionRect = GetCaptionBounds(inputRect);
            captionRect.Offset(_captionOffsetX, _captionOffsetY);

            using Font captionFont = new(_fontFamily, _captionFontSize, _captionFontStyle);
            TextRenderer.DrawText(e.Graphics, captionText, captionFont,
                captionRect, colors.caption,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
        }
    }

    private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
    {
        GraphicsPath path = new();
        if (rect.Width <= 0 || rect.Height <= 0)
            return path;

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

    protected override void Dispose(bool disposing)
    {
        if (disposing && _innerTextBox is not null)
        {
            _innerTextBox.TextChanged -= InnerTextBox_TextChanged;
        }

        base.Dispose(disposing);
    }
}
