using EV.Controls.Enums;
using EV.Controls.Themes;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace EV.Controls.Controls;

public enum EVSummaryFunction
{
    None,
    Sum,
    Average,
    Count,
    Min,
    Max
}

public class EVDataGridView : DataGridView
{
    private readonly Dictionary<string, EVSummaryFunction> _columnSummaries =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly ProgressBar _footerProgressBar;

    private EVThemeMode _themeMode = EVThemeMode.Light;

    private bool _showRowNumbers = false;
    private int _rowNumberWidth = 42;
    private string _emptyText = "No data to display.";

    private bool _showFooterBar = true;
    private int _footerHeight = 28;
    private string _footerStatusText = string.Empty;
    private string _summaryFormat = "N0";
    private bool _showFooterProgress = true;

    private Color _headerBackColor = Color.Empty;
    private Color _headerForeColor = Color.Empty;
    private Color _rowBackColor = Color.Empty;
    private Color _alternatingRowBackColor = Color.Empty;
    private Color _rowForeColor = Color.Empty;
    private Color _selectionBackColor = Color.Empty;
    private Color _selectionForeColor = Color.Empty;
    private Color _gridLineColor = Color.Empty;
    private Color _emptyTextColor = Color.Empty;
    private Color _footerBackColor = Color.Empty;
    private Color _footerForeColor = Color.Empty;

    public EVDataGridView()
    {
        EnableDoubleBuffering();

        BorderStyle = BorderStyle.None;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        EnableHeadersVisualStyles = false;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        MultiSelect = true;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
        ColumnHeadersHeight = 36;
        RowTemplate.Height = 32;

        _footerProgressBar = new ProgressBar
        {
            Name = "_footerProgressBar",
            Visible = true,
            Style = ProgressBarStyle.Continuous,
            Minimum = 0,
            Maximum = 100,
            Value = 0
        };
        _footerProgressBar.Paint += OnFooterProgressBarPaint;
        Controls.Add(_footerProgressBar);

        ApplyThemeVisuals();
        UpdateFooterPadding();
        LayoutFooterProgressBar();
        ApplyProgressBarSquareAndLightBlue();
    }

    private float DpiScale => DeviceDpi > 0 ? DeviceDpi / 96F : 1F;

    private int ScaledFooterHeight => _showFooterBar
        ? (int)Math.Round(_footerHeight * DpiScale)
        : 0;

    private void EnableDoubleBuffering()
    {
        try
        {
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                this,
                new object[] { true });
        }
        catch
        {
            // Ignore if protected property cannot be modified
        }
    }

    private Color GetLightBlueColor()
    {
        return IsDarkThemeActive()
            ? Color.FromArgb(56, 189, 248)
            : Color.FromArgb(125, 211, 252);
    }

    private void ApplyProgressBarSquareAndLightBlue()
    {
        if (_footerProgressBar == null)
            return;

        if (_footerProgressBar.Width > 0 && _footerProgressBar.Height > 0)
        {
            _footerProgressBar.Region = new Region(
                new Rectangle(0, 0, _footerProgressBar.Width, _footerProgressBar.Height));
        }

        _footerProgressBar.ForeColor = GetLightBlueColor();
        _footerProgressBar.Invalidate();
    }

    private void OnFooterProgressBarPaint(object? sender, PaintEventArgs e)
    {
        if (sender is not ProgressBar pb)
            return;

        bool dark = IsDarkThemeActive();
        Color trackBg = dark ? Color.FromArgb(42, 46, 55) : Color.FromArgb(226, 232, 240);
        Color fillColor = GetLightBlueColor();
        Color borderColor = dark ? Color.FromArgb(71, 85, 105) : Color.FromArgb(148, 163, 184);

        Graphics g = e.Graphics;
        Rectangle rect = pb.ClientRectangle;

        using (var bgBrush = new SolidBrush(trackBg))
        {
            g.FillRectangle(bgBrush, rect);
        }

        int span = Math.Max(1, pb.Maximum - pb.Minimum);
        float ratio = Math.Clamp((pb.Value - pb.Minimum) / (float)span, 0f, 1f);
        int fillWidth = (int)Math.Round(rect.Width * ratio);

        if (fillWidth > 0)
        {
            using var fillBrush = new SolidBrush(fillColor);
            g.FillRectangle(fillBrush, rect.X, rect.Y, fillWidth, rect.Height);
        }

        using (var borderPen = new Pen(borderColor, 1F))
        {
            g.DrawRectangle(borderPen, rect.X, rect.Y, Math.Max(0, rect.Width - 1), Math.Max(0, rect.Height - 1));
        }
    }

    // =========================
    // EV APPEARANCE & FOOTER
    // =========================

    [Category("EV Appearance")]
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
            LayoutFooterProgressBar();
            ApplyProgressBarSquareAndLightBlue();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [DefaultValue(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowRowNumbers
    {
        get => _showRowNumbers;
        set
        {
            if (_showRowNumbers == value)
                return;

            _showRowNumbers = value;
            RowHeadersVisible = _showRowNumbers;
            if (_showRowNumbers)
            {
                RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
                RowHeadersWidth = (int)Math.Round(_rowNumberWidth * DpiScale);
            }
            LayoutFooterProgressBar();
            Invalidate();
        }
    }

    [Category("EV Appearance")]
    [DefaultValue(42)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int RowNumberWidth
    {
        get => _rowNumberWidth;
        set
        {
            _rowNumberWidth = Math.Clamp(value, 28, 100);
            if (_showRowNumbers)
            {
                RowHeadersWidth = (int)Math.Round(_rowNumberWidth * DpiScale);
            }
            LayoutFooterProgressBar();
        }
    }

    [Category("EV Appearance")]
    [DefaultValue("No data to display.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string EmptyText
    {
        get => _emptyText;
        set
        {
            _emptyText = value ?? string.Empty;
            Invalidate();
        }
    }

    [Category("EV Footer")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowFooterBar
    {
        get => _showFooterBar;
        set
        {
            if (_showFooterBar == value)
                return;

            _showFooterBar = value;
            UpdateFooterPadding();
            LayoutFooterProgressBar();
            Invalidate();
        }
    }

    [Category("EV Footer")]
    [Description("Footer bar height in pixels before DPI scaling.")]
    [DefaultValue(28)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int FooterHeight
    {
        get => _footerHeight;
        set
        {
            _footerHeight = Math.Clamp(value, 20, 64);
            UpdateFooterPadding();
            LayoutFooterProgressBar();
            Invalidate();
        }
    }

    [Category("EV Footer")]
    [DefaultValue("")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string FooterStatusText
    {
        get => _footerStatusText;
        set
        {
            _footerStatusText = value ?? string.Empty;
            Invalidate();
        }
    }

    [Category("EV Footer")]
    [DefaultValue("N0")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string SummaryFormat
    {
        get => _summaryFormat;
        set
        {
            _summaryFormat = string.IsNullOrWhiteSpace(value) ? "N0" : value;
            Invalidate();
        }
    }

    [Category("EV Footer")]
    [DefaultValue(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowFooterProgress
    {
        get => _showFooterProgress;
        set
        {
            _showFooterProgress = value;
            _footerProgressBar.Visible = _showFooterBar && value;
            LayoutFooterProgressBar();
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int ProgressValue
    {
        get => _footerProgressBar.Value;
        set
        {
            if (_footerProgressBar.Maximum <= _footerProgressBar.Minimum)
            {
                _footerProgressBar.Minimum = 0;
                _footerProgressBar.Maximum = 100;
            }

            _footerProgressBar.Value = Math.Clamp(value, _footerProgressBar.Minimum, _footerProgressBar.Maximum);
            _footerProgressBar.Refresh();
            Invalidate();
        }
    }

    public void SetLoading(bool loading, string? statusText = null, int? progressValue = null)
    {
        _ = loading;

        if (statusText != null)
            _footerStatusText = statusText;

        if (progressValue.HasValue)
        {
            if (_footerProgressBar.Maximum <= _footerProgressBar.Minimum)
            {
                _footerProgressBar.Minimum = 0;
                _footerProgressBar.Maximum = 100;
            }

            _footerProgressBar.Value = Math.Clamp(progressValue.Value, _footerProgressBar.Minimum, _footerProgressBar.Maximum);
        }

        _showFooterProgress = true;
        LayoutFooterProgressBar();
        _footerProgressBar.Refresh();
        Invalidate();
    }

    // =========================
    // EV COLORS (EMPTY = AUTO)
    // =========================

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HeaderBackColor
    {
        get => _headerBackColor;
        set { _headerBackColor = value; ApplyThemeVisuals(); Invalidate(); }
    }

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HeaderForeColor
    {
        get => _headerForeColor;
        set { _headerForeColor = value; ApplyThemeVisuals(); Invalidate(); }
    }

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color RowBackColor
    {
        get => _rowBackColor;
        set { _rowBackColor = value; ApplyThemeVisuals(); Invalidate(); }
    }

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color AlternatingRowBackColor
    {
        get => _alternatingRowBackColor;
        set { _alternatingRowBackColor = value; ApplyThemeVisuals(); Invalidate(); }
    }

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color RowForeColor
    {
        get => _rowForeColor;
        set { _rowForeColor = value; ApplyThemeVisuals(); Invalidate(); }
    }

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SelectionBackColor
    {
        get => _selectionBackColor;
        set { _selectionBackColor = value; ApplyThemeVisuals(); Invalidate(); }
    }

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color SelectionForeColor
    {
        get => _selectionForeColor;
        set { _selectionForeColor = value; ApplyThemeVisuals(); Invalidate(); }
    }

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color GridLineColor
    {
        get => _gridLineColor;
        set { _gridLineColor = value; ApplyThemeVisuals(); Invalidate(); }
    }

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color EmptyTextColor
    {
        get => _emptyTextColor;
        set { _emptyTextColor = value; Invalidate(); }
    }

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FooterBackColor
    {
        get => _footerBackColor;
        set { _footerBackColor = value; Invalidate(); }
    }

    [Category("EV Colors")]
    [DefaultValue(typeof(Color), "")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FooterForeColor
    {
        get => _footerForeColor;
        set { _footerForeColor = value; Invalidate(); }
    }

    // =========================
    // LIST & SELECTION SUMMARY API
    // =========================

    public void SetColumnSummary(string columnNameOrProperty, EVSummaryFunction function)
    {
        if (string.IsNullOrWhiteSpace(columnNameOrProperty))
            return;

        if (function == EVSummaryFunction.None)
            _columnSummaries.Remove(columnNameOrProperty);
        else
            _columnSummaries[columnNameOrProperty] = function;

        Invalidate();
    }

    public void ClearColumnSummaries()
    {
        _columnSummaries.Clear();
        Invalidate();
    }

    public void SetItems<T>(IEnumerable<T> items)
    {
        DataSource = null;
        DataSource = new BindingList<T>(items?.ToList() ?? new List<T>());
        Invalidate();
    }

    public IEnumerable<T> GetSelectedItems<T>() where T : class
    {
        foreach (DataGridViewRow row in SelectedRows)
        {
            if (row.DataBoundItem is T item)
            {
                yield return item;
            }
        }
    }

    private void UpdateFooterPadding()
    {
        Padding = new Padding(0, 0, 0, ScaledFooterHeight);
    }

    private void LayoutFooterProgressBar()
    {
        if (_footerProgressBar == null)
            return;

        if (!_showFooterBar || !_showFooterProgress)
        {
            _footerProgressBar.Visible = false;
            return;
        }

        int footerH = ScaledFooterHeight;
        int topY = Height - footerH;
        int leftX = RowHeadersVisible ? RowHeadersWidth + 10 : 10;
        int barWidth = (int)Math.Round(160 * DpiScale);
        int barHeight = Math.Max(8, Math.Min(11, footerH - (int)Math.Round(16 * DpiScale)));
        _footerProgressBar.Size = new Size(barWidth, barHeight);
        _footerProgressBar.Location = new Point(leftX, topY + (footerH - barHeight) / 2);
        ApplyProgressBarSquareAndLightBlue();
        _footerProgressBar.Visible = true;
        _footerProgressBar.BringToFront();
    }

    // =========================
    // OVERRIDES & PAINTING
    // =========================

    protected override void OnParentChanged(EventArgs e)
    {
        base.OnParentChanged(e);
        if (Parent is EVForm evForm)
        {
            ThemeMode = evForm.ThemeMode;
        }
        else if (Parent is EVPanel evPanel)
        {
            ThemeMode = evPanel.ThemeMode;
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateFooterPadding();
        LayoutFooterProgressBar();
        Invalidate();
    }

    protected override void OnScroll(ScrollEventArgs e)
    {
        base.OnScroll(e);
        if (_showFooterBar)
            Invalidate();
    }

    protected override void OnColumnWidthChanged(DataGridViewColumnEventArgs e)
    {
        base.OnColumnWidthChanged(e);
        if (_showFooterBar)
            Invalidate();
    }

    protected override void OnCellValueChanged(DataGridViewCellEventArgs e)
    {
        base.OnCellValueChanged(e);
        if (_showFooterBar)
            Invalidate();
    }

    protected override void OnSelectionChanged(EventArgs e)
    {
        base.OnSelectionChanged(e);
        if (_showFooterBar)
            Invalidate();
    }

    protected override void OnRowPostPaint(DataGridViewRowPostPaintEventArgs e)
    {
        base.OnRowPostPaint(e);

        if (_showRowNumbers && RowHeadersVisible && e.RowIndex >= 0)
        {
            string indexText = (e.RowIndex + 1).ToString();
            Color textColor = RowHeadersDefaultCellStyle.ForeColor.IsEmpty
                ? ForeColor
                : RowHeadersDefaultCellStyle.ForeColor;

            Rectangle headerBounds = new Rectangle(
                e.RowBounds.Left,
                e.RowBounds.Top,
                RowHeadersWidth,
                e.RowBounds.Height);

            TextRenderer.DrawText(
                e.Graphics,
                indexText,
                Font,
                headerBounds,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        int footerH = ScaledFooterHeight;
        int contentHeight = Math.Max(0, Height - footerH);

        if (!string.IsNullOrWhiteSpace(_emptyText) && IsGridEffectivelyEmpty())
        {
            bool dark = IsDarkThemeActive();
            Color emptyColor = _emptyTextColor.IsEmpty
                ? (dark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139))
                : _emptyTextColor;

            int topOffset = ColumnHeadersVisible ? ColumnHeadersHeight : 0;
            Rectangle emptyBounds = new Rectangle(
                0,
                topOffset,
                Width,
                Math.Max(24, contentHeight - topOffset));

            TextRenderer.DrawText(
                e.Graphics,
                _emptyText,
                Font,
                emptyBounds,
                emptyColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        if (_showFooterBar && footerH > 0)
        {
            PaintStatusFooter(e.Graphics, new Rectangle(0, contentHeight, Width, footerH));
        }
    }

    private void PaintStatusFooter(Graphics g, Rectangle footerRect)
    {
        bool dark = IsDarkThemeActive();

        Color bg = _footerBackColor.IsEmpty
            ? (dark ? Color.FromArgb(30, 30, 36) : Color.FromArgb(241, 245, 249))
            : _footerBackColor;

        Color mutedFg = dark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139);
        Color activeFg = _footerForeColor.IsEmpty
            ? (dark ? EVColors.DarkText : EVColors.LightText)
            : _footerForeColor;

        Color border = _gridLineColor.IsEmpty
            ? (dark ? EVColors.DarkBorder : EVColors.LightBorder)
            : _gridLineColor;

        using SolidBrush bgBrush = new SolidBrush(bg);
        g.FillRectangle(bgBrush, footerRect);

        using Pen borderPen = new Pen(border, 1F);
        g.DrawLine(borderPen, footerRect.Left, footerRect.Top, footerRect.Right, footerRect.Top);

        string selectionStats = BuildSelectionStatsText();
        int rightReserved = 0;

        if (!string.IsNullOrEmpty(selectionStats))
        {
            Size sz = TextRenderer.MeasureText(g, selectionStats, Font);
            rightReserved = sz.Width + 16;

            Rectangle rightRect = new Rectangle(
                footerRect.Right - sz.Width - 10,
                footerRect.Y,
                sz.Width,
                footerRect.Height);

            TextRenderer.DrawText(
                g,
                selectionStats,
                Font,
                rightRect,
                activeFg,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        if (!string.IsNullOrWhiteSpace(_footerStatusText))
        {
            int leftX = _showFooterProgress && _footerProgressBar.Visible
                ? _footerProgressBar.Right + 10
                : (RowHeadersVisible ? RowHeadersWidth + 10 : 10);

            int leftWidth = Math.Max(40, footerRect.Width - leftX - rightReserved - 8);
            Rectangle leftRect = new Rectangle(leftX, footerRect.Y, leftWidth, footerRect.Height);

            TextRenderer.DrawText(
                g,
                _footerStatusText,
                Font,
                leftRect,
                mutedFg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }
    }

    private string BuildSelectionStatsText()
    {
        bool hasMultiSelection = SelectionMode == DataGridViewSelectionMode.FullRowSelect
            ? SelectedRows.Count > 1
            : SelectedCells.Count > 1;

        if (!hasMultiSelection)
            return string.Empty;

        var numericCells = new List<double>();
        int totalCells = SelectedCells.Count;

        foreach (DataGridViewCell cell in SelectedCells)
        {
            if (cell.OwningColumn != null && !cell.OwningColumn.Visible)
                continue;

            if (cell.Value != null && cell.Value != DBNull.Value && TryConvertToDouble(cell.Value, out double d))
            {
                numericCells.Add(d);
            }
        }

        if (numericCells.Count > 0)
        {
            double sum = numericCells.Sum();
            double avg = numericCells.Average();
            double min = numericCells.Min();
            double max = numericCells.Max();

            return $"Count: {totalCells}   Sum: {sum.ToString(_summaryFormat)}   Avg: {avg.ToString("N1")}   Min: {min.ToString(_summaryFormat)}   Max: {max.ToString(_summaryFormat)}";
        }

        return totalCells > 0 ? $"Count: {totalCells}" : string.Empty;
    }

    private static bool TryConvertToDouble(object value, out double result)
    {
        switch (value)
        {
            case byte b: result = b; return true;
            case sbyte sb: result = sb; return true;
            case short s: result = s; return true;
            case ushort us: result = us; return true;
            case int i: result = i; return true;
            case uint ui: result = ui; return true;
            case long l: result = l; return true;
            case ulong ul: result = ul; return true;
            case float f: result = f; return true;
            case double d: result = d; return true;
            case decimal dec: result = (double)dec; return true;
            default:
                return double.TryParse(
                    value.ToString(),
                    NumberStyles.Any,
                    CultureInfo.CurrentCulture,
                    out result);
        }
    }

    private bool IsGridEffectivelyEmpty()
    {
        if (Rows.Count == 0)
            return true;

        if (Rows.Count == 1 && Rows[0].IsNewRow)
            return true;

        if (DataSource is IList list && list.Count == 0)
            return true;

        return false;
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
            // Ignore registry access errors
        }

        return false;
    }

    private void ApplyThemeVisuals()
    {
        bool dark = IsDarkThemeActive();

        Color rowBg = _rowBackColor.IsEmpty
            ? (dark ? Color.FromArgb(24, 24, 28) : Color.White)
            : _rowBackColor;

        Color altRowBg = _alternatingRowBackColor.IsEmpty
            ? (dark ? Color.FromArgb(32, 32, 38) : Color.FromArgb(248, 250, 252))
            : _alternatingRowBackColor;

        Color rowFg = _rowForeColor.IsEmpty
            ? (dark ? EVColors.DarkText : EVColors.LightText)
            : _rowForeColor;

        Color headerBg = _headerBackColor.IsEmpty
            ? (dark ? Color.FromArgb(39, 39, 46) : Color.FromArgb(241, 245, 249))
            : _headerBackColor;

        Color headerFg = _headerForeColor.IsEmpty
            ? (dark ? EVColors.DarkText : EVColors.LightText)
            : _headerForeColor;

        Color selBg = _selectionBackColor.IsEmpty ? EVColors.Primary : _selectionBackColor;
        Color selFg = _selectionForeColor.IsEmpty ? GetContrastingTextColor(selBg) : _selectionForeColor;

        Color gridLine = _gridLineColor.IsEmpty
            ? (dark ? EVColors.DarkBorder : EVColors.LightBorder)
            : _gridLineColor;

        BackgroundColor = rowBg;
        ForeColor = rowFg;
        GridColor = gridLine;

        DefaultCellStyle.BackColor = rowBg;
        DefaultCellStyle.ForeColor = rowFg;
        DefaultCellStyle.SelectionBackColor = selBg;
        DefaultCellStyle.SelectionForeColor = selFg;

        AlternatingRowsDefaultCellStyle.BackColor = altRowBg;
        AlternatingRowsDefaultCellStyle.ForeColor = rowFg;
        AlternatingRowsDefaultCellStyle.SelectionBackColor = selBg;
        AlternatingRowsDefaultCellStyle.SelectionForeColor = selFg;

        ColumnHeadersDefaultCellStyle.BackColor = headerBg;
        ColumnHeadersDefaultCellStyle.ForeColor = headerFg;
        ColumnHeadersDefaultCellStyle.SelectionBackColor = headerBg;
        ColumnHeadersDefaultCellStyle.SelectionForeColor = headerFg;

        RowHeadersDefaultCellStyle.BackColor = headerBg;
        RowHeadersDefaultCellStyle.ForeColor = headerFg;
        RowHeadersDefaultCellStyle.SelectionBackColor = selBg;
        RowHeadersDefaultCellStyle.SelectionForeColor = selFg;
    }

    private static Color GetContrastingTextColor(Color bg)
    {
        double luminance = (0.299 * bg.R + 0.587 * bg.G + 0.114 * bg.B) / 255.0;
        return luminance > 0.55 ? Color.FromArgb(24, 24, 27) : Color.White;
    }
}