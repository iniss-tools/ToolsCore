using System.ComponentModel;
using System.Drawing.Printing;
using System.Globalization;
using Serilog;
using ToolsCore.Icons;
using ToolsCore.Iniss.Sheets;
using ToolsCore.Properties;
using ToolsCore.Tools;
using ToolsCore.XML;

namespace ToolsCore.Forms.Print;

/// <summary>
/// Tlac zoznamu s nahladom: vyber a poradie stlpcov, zoradenie, rozlozenie (napr. zvlast prichody a odchody), den,
/// orientacia a velkost pisma; tlac na tlaciaren, ulozenie do PDF (tlaciaren Microsoft Print to PDF) a ulozenie
/// tabulky do Excelu alebo CSV. Nastavenie si okno pamata v konfiguracii podla <see cref="SheetPrintRequest.Id" />.
/// </summary>
public partial class FPrintSheet : Form
{
    private const string PdfPrinter = "Microsoft Print to PDF";
    private static readonly double[] Zooms = [0, 0, 0.5, 0.75, 1, 1.5];
    private const int ZoomWhole = 0;
    private const int ZoomWidth = 1;

    private readonly SheetPrintRequest _request;
    private readonly Func<ConfigBase> _config;
    private readonly Action _save;
    private readonly SheetPrintDocument _document = new();
    private readonly ToolTip _tips;
    private IReadOnlyList<Sheet> _sections = [];
    private bool _loading = true;

    /// <summary>
    /// Okno tlace zoznamu.
    /// </summary>
    /// <param name="request">Zoznam a jeho stlpce.</param>
    /// <param name="config">Aktualna konfiguracia programu (zapamatane nastavenie tlace).</param>
    /// <param name="save">Zapise konfiguraciu do suboru.</param>
    public FPrintSheet(SheetPrintRequest request, Func<ConfigBase> config, Action save)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(save);
        _request = request;
        _config = config;
        _save = save;

        InitializeComponent();
        this.ApplyThemeAndFonts();
        components ??= new Container();
        _tips = new ToolTip(components);
        components.Add(_document);
        _tips.SetToolTip(bUp, Resources.Print_MoveUp);
        _tips.SetToolTip(bDown, Resources.Print_MoveDown);
        _document.EndPrint += (_, _) =>
        {
            if (IsHandleCreated)
                BeginInvoke(UpdatePageLabel);
        };

        LoadOptions(config().PrintOf(request.Id));
        CompactOptions();
        ppcPreview.Document = _document;
        _loading = false;
    }

    /// <summary>Riadok zoznamu stlpcov.</summary>
    private sealed record ColumnItem(SheetColumn Column)
    {
        public override string ToString() => Column.Header;
    }

    private void LoadOptions(PrintSettings? settings)
    {
        tbTitle.Text = _request.Title;

        cboLayout.Items.AddRange([.. _request.Layouts]);
        if (cboLayout.Items.Count > 0)
            cboLayout.SelectedIndex = Math.Clamp(settings?.Layout ?? 0, 0, cboLayout.Items.Count - 1);

        if (_request.Day is { } day)
        {
            cboxDay.Text = day.Text;
            dtpDay.Value = day.Default.ToDateTime(TimeOnly.MinValue);
            cboxDay.Checked = day.Required;
            cboxDay.Enabled = !day.Required;
            dtpDay.Enabled = day.Required;
        }

        // stlpce v zapamatanom poradi, nove stlpce programu na koniec
        var columns = _request.Columns;
        var saved = settings?.Columns ?? [];
        var known = settings is not null ? new HashSet<string>(saved) : null;
        var ordered = saved
            .Select(key => columns.FirstOrDefault(column => column.Key == key))
            .OfType<SheetColumn>()
            .Concat(columns.Where(column => !saved.Contains(column.Key)))
            .ToList();
        foreach (var column in ordered)
        {
            var visible = known?.Contains(column.Key) ?? !_request.HiddenByDefault.Contains(column.Key);
            clbColumns.Items.Add(new ColumnItem(column), visible);
        }

        cboSort.Items.Add(Resources.Print_SortProgram);
        foreach (var column in columns)
            cboSort.Items.Add(new ColumnItem(column));
        var sort = columns.ToList().FindIndex(column => column.Key == settings?.Sort);
        cboSort.SelectedIndex = sort + 1;
        cboxDescending.Checked = settings?.Descending ?? false;

        rbLandscape.Checked = settings?.Landscape ?? false;
        rbPortrait.Checked = !rbLandscape.Checked;
        nudFontSize.Value = Math.Clamp((decimal)(settings?.FontSize ?? 8.5f), nudFontSize.Minimum, nudFontSize.Maximum);

        tscbZoom.Items.AddRange([
            Resources.Print_ZoomWhole, Resources.Print_ZoomWidth,
            .. Zooms.Skip(2).Select(zoom => zoom.ToString("P0", CultureInfo.CurrentCulture))
        ]);
        tscbZoom.SelectedIndex = ZoomWhole;
    }

    /// <summary>
    /// Bez volby rozlozenia alebo dna sa zoznam stlpcov posunie hore na ich miesto.
    /// </summary>
    private void CompactOptions()
    {
        var hideLayout = cboLayout.Items.Count <= 1;
        var hideDay = _request.Day is null;
        lLayout.Visible = cboLayout.Visible = !hideLayout;
        cboxDay.Visible = dtpDay.Visible = !hideDay;

        // volitelne riadky idu od miesta rozlozenia; medzera pred stlpcami ostane ako v navrhu
        var top = hideLayout ? lLayout.Top : cboxDay.Top;
        if (!hideDay)
        {
            var gap = lColumns.Top - dtpDay.Bottom;
            var shift = cboxDay.Top - top;
            cboxDay.Top -= shift;
            dtpDay.Top -= shift;
            top = dtpDay.Bottom + gap;
        }

        var delta = lColumns.Top - top;
        if (delta <= 0)
            return;
        lColumns.Top -= delta;
        clbColumns.Top -= delta;
        clbColumns.Height += delta;
        bUp.Top -= delta;
        bDown.Top -= delta;
    }

    private void FPrintSheet_Load(object? sender, EventArgs e)
    {
        ApplyColors();
        this.WhenThemeChanged(ApplyColors);
        ActiveControl = clbColumns;
        Rebuild();
    }

    // plocha okolo stran nahladu a ikony tlacidiel podla schemy
    private void ApplyColors()
    {
        ppcPreview.BackColor = pPreview.BackColor;
        bUp.Image = IconImages.For(bUp, "arrow-up");
        bDown.Image = IconImages.For(bDown, "arrow-down");
    }

    // ---- nahlad ----

    private DateOnly? Day => _request.Day is not null && cboxDay.Checked ? DateOnly.FromDateTime(dtpDay.Value) : null;

    private void Rebuild()
    {
        if (_loading)
            return;

        _sections = _request.Build(Math.Max(0, cboLayout.SelectedIndex), Day);
        UpdateDocument();
    }

    /// <summary>Casti so zvolenymi stlpcami a zoradenim - na tlac aj ulozenie.</summary>
    private List<Sheet> CurrentSections()
    {
        var keys = clbColumns.CheckedItems.OfType<ColumnItem>().Select(item => item.Column.Key).ToList();
        var sort = cboSort.SelectedItem is ColumnItem item ? item.Column.Key : null;
        return _sections
            .Select(section => (sort is null ? section : section.SortBy(sort, cboxDescending.Checked)).Select(keys))
            .ToList();
    }

    private string Subtitle => Day is { } day
        ? string.Join(", ", new[] { _request.Subtitle, day.ToString("d", CultureInfo.CurrentCulture) }.Where(text => text.Length > 0))
        : _request.Subtitle;

    private void UpdateDocument()
    {
        _document.Title = tbTitle.Text;
        _document.Subtitle = Subtitle;
        _document.Sections = CurrentSections();
        _document.DefaultPageSettings.Landscape = rbLandscape.Checked;
        _document.SetFontSize((float)nudFontSize.Value);
        cboxDescending.Enabled = cboSort.SelectedIndex > 0;
        ppcPreview.InvalidatePreview();
        ApplyZoom();
    }

    private void UpdatePageLabel()
    {
        var count = Math.Max(1, _document.PageCount);
        if (ppcPreview.StartPage >= count)
            ppcPreview.StartPage = count - 1;
        tslPage.Text = string.Format(CultureInfo.CurrentCulture, Resources.Print_Page, ppcPreview.StartPage + 1, count);
        tsbPrev.Enabled = ppcPreview.StartPage > 0;
        tsbNext.Enabled = ppcPreview.StartPage < count - 1;
    }

    private void ApplyZoom()
    {
        switch (tscbZoom.SelectedIndex)
        {
            case ZoomWhole or < 0:
                ppcPreview.AutoZoom = true;
                break;
            case ZoomWidth:
                var page = _document.DefaultPageSettings.Bounds.Width; // stotiny palca
                var pixels = page / 100.0 * DeviceDpi;
                ppcPreview.Zoom = Math.Max(0.1, (ppcPreview.ClientSize.Width - LogicalToDeviceUnits(40)) / pixels);
                break;
            default:
                ppcPreview.Zoom = Zooms[tscbZoom.SelectedIndex];
                break;
        }
    }

    /// <inheritdoc />
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (!_loading && tscbZoom.SelectedIndex == ZoomWidth)
            ApplyZoom();
    }

    private void Option_Changed(object? sender, EventArgs e) => Rebuild();

    private void cboxDay_CheckedChanged(object? sender, EventArgs e)
    {
        dtpDay.Enabled = cboxDay.Checked;
        Rebuild();
    }

    // stav zaskrtnutia sa zmeni az po udalosti
    private void clbColumns_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (!_loading && IsHandleCreated)
            BeginInvoke(UpdateDocument);
    }

    private void bUp_Click(object? sender, EventArgs e) => MoveColumn(-1);

    private void bDown_Click(object? sender, EventArgs e) => MoveColumn(1);

    private void MoveColumn(int step)
    {
        var index = clbColumns.SelectedIndex;
        var target = index + step;
        if (index < 0 || target < 0 || target >= clbColumns.Items.Count)
            return;

        var item = clbColumns.Items[index];
        var isChecked = clbColumns.GetItemChecked(index);
        _loading = true;
        clbColumns.Items.RemoveAt(index);
        clbColumns.Items.Insert(target, item);
        clbColumns.SetItemChecked(target, isChecked);
        clbColumns.SelectedIndex = target;
        _loading = false;
        UpdateDocument();
    }

    private void tsbPrev_Click(object? sender, EventArgs e) => ppcPreview.StartPage = Math.Max(0, ppcPreview.StartPage - 1);

    private void tsbNext_Click(object? sender, EventArgs e) => ppcPreview.StartPage = Math.Min(_document.PageCount - 1, ppcPreview.StartPage + 1);

    private void ppcPreview_StartPageChanged(object? sender, EventArgs e) => UpdatePageLabel();

    private void tscbZoom_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loading)
            ApplyZoom();
    }

    // ---- tlac a ulozenie ----

    private bool HasColumns()
    {
        if (clbColumns.CheckedItems.Count > 0)
            return true;
        Utils.ShowWarning(Resources.Print_NoColumns);
        return false;
    }

    private async void bPrint_Click(object? sender, EventArgs e)
    {
        if (!HasColumns())
            return;
        if (PrinterSettings.InstalledPrinters.Count == 0)
        {
            Utils.ShowError(Resources.Print_NoPrinter);
            return;
        }

        using var dialog = new PrintDialog();
        dialog.Document = _document;
        dialog.UseEXDialog = true;
        if (await dialog.ShowDialogAsync(this) != DialogResult.OK || IsDisposed)
            return;

        // tlaciaren mohla mat inu orientaciu - plati volba okna
        _document.DefaultPageSettings.Landscape = rbLandscape.Checked;
        Print(_document.PrinterSettings.PrinterName, null);
        UpdateDocument();
    }

    private async void bPdf_Click(object? sender, EventArgs e)
    {
        if (!HasColumns())
            return;
        if (!PrinterSettings.InstalledPrinters.Cast<string>().Contains(PdfPrinter, StringComparer.OrdinalIgnoreCase))
        {
            Utils.ShowError(Resources.Print_NoPdfPrinter);
            return;
        }

        using var dialog = new SaveFileDialog();
        dialog.Filter = Resources.Print_PdfFilter;
        dialog.FileName = SheetExport.SafeFileName(tbTitle.Text);
        dialog.DefaultExt = "pdf";
        dialog.AddExtension = true;
        if (await dialog.ShowDialogAsync(this) != DialogResult.OK || IsDisposed)
            return;

        var original = _document.PrinterSettings;
        try
        {
            // tlaciaren PDF prepisanie suboru nepotvrdzuje - na prepisanie sa uz opytal dialog
            File.Delete(dialog.FileName);
            Print(PdfPrinter, dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log.Error(ex, "PDF {Path} sa nepodarilo ulozit", dialog.FileName);
            Utils.ShowError(string.Format(CultureInfo.CurrentCulture, Resources.Sheet_SaveFailed, dialog.FileName, ex.Message));
        }
        finally
        {
            _document.PrinterSettings = original;
            UpdateDocument();
        }
    }

    /// <summary>
    /// Vytlaci dokument na tlaciaren; so suborom ho tlaciaren zapise do suboru (PDF) bez dialogu priebehu.
    /// </summary>
    private void Print(string printer, string? file)
    {
        UpdateDocument();
        var landscape = rbLandscape.Checked;
        if (file is not null)
        {
            _document.PrinterSettings = new PrinterSettings { PrinterName = printer, PrintToFile = true, PrintFileName = file };
            _document.DefaultPageSettings.Landscape = landscape;
        }

        var controller = _document.PrintController;
        try
        {
            if (file is not null)
                _document.PrintController = new StandardPrintController();
            _document.Print();
            Log.Information("Zoznam {Title} vytlaceny na {Printer} ({Path})", tbTitle.Text, printer, file ?? "");
        }
        catch (Exception ex) when (ex is InvalidPrinterException or Win32Exception)
        {
            Log.Error(ex, "Zoznam {Title} sa nepodarilo vytlacit na {Printer}", tbTitle.Text, printer);
            Utils.ShowError(string.Format(CultureInfo.CurrentCulture, Resources.Print_Failed, ex.Message));
        }
        finally
        {
            _document.PrintController = controller;
        }
    }

    private async void bExport_Click(object? sender, EventArgs e)
    {
        if (HasColumns())
            await SheetExport.SaveAsync(this, CurrentSections(), tbTitle.Text);
    }

    // ---- nastavenie ----

    /// <inheritdoc />
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        var config = _config();
        config.SetPrint(new PrintSettings
        {
            Id = _request.Id,
            Columns = clbColumns.CheckedItems.OfType<ColumnItem>().Select(item => item.Column.Key).ToList(),
            Sort = cboSort.SelectedItem is ColumnItem sort ? sort.Column.Key : "",
            Descending = cboxDescending.Checked,
            Layout = Math.Max(0, cboLayout.SelectedIndex),
            Landscape = rbLandscape.Checked,
            FontSize = (float)nudFontSize.Value
        });
        _save();
        base.OnFormClosed(e);
    }
}
