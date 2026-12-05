using System.Globalization;
using ExControls;
using Serilog;
using ToolsCore.Forms.Print;
using ToolsCore.Icons;
using ToolsCore.Iniss.Comparison;
using ToolsCore.Iniss.Sheets;
using ToolsCore.Properties;
using ToolsCore.Tools;
using ToolsCore.XML;

namespace ToolsCore.Forms.Compare;

/// <summary>
/// Panel Porovnanie v hlavnom okne (GVDEditor, GVXEditor): zmenene polozky dvoch zdrojov udajov s filtrami druhu zmeny,
/// oblasti a stanice, zmenene udaje vybranej polozky, ulozenie do tabulky a tlac. Co porovnat, vyberie program po
/// <see cref="CompareRequested" /> a spusti <see cref="CompareAsync" />; Porovnat znova zopakuje posledne porovnanie.
/// Po zmene udajov mimo panela vysledok zastara (<see cref="MarkStale" />).
/// </summary>
public partial class CompareView : UserControl
{
    private const string PrintId = "Compare";
    private const int LayoutKinds = 1;
    private const int LayoutAreas = 2;

    private readonly Func<ConfigBase> _config;
    private readonly Action _saveConfig;
    private Func<Func<CompareResult>?>? _prepare;
    private CompareResult? _result;
    private bool _stale;
    private bool _filling;
    private bool _busy;
    private Task _comparison = Task.CompletedTask;

    /// <summary>
    /// Novy panel.
    /// </summary>
    /// <param name="config">Aktualna konfiguracia programu (zapamatane nastavenie tlace).</param>
    /// <param name="saveConfig">Zapise konfiguraciu do suboru.</param>
    public CompareView(Func<ConfigBase> config, Action saveConfig)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(saveConfig);
        _config = config;
        _saveConfig = saveConfig;
        InitializeComponent();
        dgvItems.AutoGenerateColumns = false;
        dgvChanges.AutoGenerateColumns = false;
        ShowResult(null);
    }

    /// <summary>
    /// Pouzivatel chce porovnat - program sa opyta na zdroje a spusti <see cref="CompareAsync" />.
    /// </summary>
    public event EventHandler? CompareRequested;

    /// <summary>
    /// Pouzivatel otvoril polozku s cielom (dvojklik alebo Enter).
    /// </summary>
    public event EventHandler<CompareItemEventArgs>? ItemActivated;

    /// <summary>Tabulka poloziek (sirky a poradie stlpcov si pamata hlavne okno).</summary>
    public DataGridView Grid => dgvItems;

    /// <summary>Tabulka zmenenych udajov vybranej polozky.</summary>
    public DataGridView ChangesGrid => dgvChanges;

    /// <summary>Posledny vysledok; <see langword="null" /> = este sa neporovnavalo.</summary>
    public CompareResult? Result => _result;

    /// <summary>Udaje sa od porovnania zmenili.</summary>
    public bool IsStale => _stale;

    /// <summary>Prebiehajuce alebo posledne porovnanie (harness snimok na neho caka).</summary>
    public Task Comparison => _comparison;

    /// <summary>
    /// Porovna udaje, ak porovnanie uz nebezi.
    /// </summary>
    /// <param name="prepare">
    /// Na vlakne okna zachyti udaje (napr. otvoreny grafikon) a vrati porovnanie, ktore bezi na pozadi;
    /// <see langword="null" /> = nie je co porovnat (panel sa vyprazdni). Porovnat znova ho zavola znova.
    /// </param>
    public Task CompareAsync(Func<Func<CompareResult>?> prepare)
    {
        ArgumentNullException.ThrowIfNull(prepare);
        if (_comparison.IsCompleted)
            _comparison = RunAsync(prepare);
        return _comparison;
    }

    /// <summary>
    /// Udaje sa zmenili mimo panela - vysledok uz nemusi platit.
    /// </summary>
    public void MarkStale()
    {
        if (_result is null || _stale)
            return;
        _stale = true;
        UpdateState();
    }

    /// <summary>
    /// Iny alebo ziadny dokument - vysledok aj posledne porovnanie sa zahodia.
    /// </summary>
    public void Clear()
    {
        _prepare = null;
        _stale = false;
        ShowResult(null);
    }

    private async Task RunAsync(Func<Func<CompareResult>?> prepare)
    {
        SetBusy(true);
        try
        {
            if (prepare() is not { } work)
            {
                Clear();
                return;
            }

            _prepare = prepare;
            var result = await Task.Run(work);
            if (IsDisposed)
                return;
            Log.Information("Porovnanie {Old} a {New}: {Count} zmenenych poloziek", result.OldName, result.NewName, result.Items.Count);
            _stale = false;
            ShowResult(result);
        }
        catch (Exception e)
        {
            Log.Error(e, "Porovnanie zlyhalo");
            Utils.ShowError(string.Format(CultureInfo.CurrentCulture, Resources.Compare_Failed, e.Message));
        }
        finally
        {
            if (!IsDisposed)
                SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        UseWaitCursor = busy;
        tsbCompare.Enabled = !busy;
        if (busy)
        {
            tsbRefresh.Enabled = false;
            tslStatus.Text = Resources.Compare_Running;
        }
        else
            UpdateState();
    }

    private void ShowResult(CompareResult? result)
    {
        _result = result;
        var items = result?.Items ?? [];
        tsbAdded.Text = string.Format(CultureInfo.CurrentCulture, Resources.Compare_Added, items.Count(item => item.Kind == ChangeKind.Added));
        tsbRemoved.Text = string.Format(CultureInfo.CurrentCulture, Resources.Compare_Removed, items.Count(item => item.Kind == ChangeKind.Removed));
        tsbChanged.Text = string.Format(CultureInfo.CurrentCulture, Resources.Compare_Changed, items.Count(item => item.Kind == ChangeKind.Changed));

        _filling = true;
        try
        {
            FillChoices(tscbArea, items.Select(item => item.Area));
            var stations = items.SelectMany(item => item.Stations).Where(station => station.Length > 0).ToList();
            FillChoices(tscbStation, stations);
            tslStation.Visible = tscbStation.Visible = stations.Count > 0;
            cStation.Visible = stations.Count > 0;
        }
        finally
        {
            _filling = false;
        }

        Fill();
    }

    // „(vsetko)“ a hodnoty v poradi vyskytu; vybrana hodnota ostane, ak este je
    private static void FillChoices(ExToolStripComboBox combo, IEnumerable<string> values)
    {
        var selected = combo.SelectedIndex > 0 ? combo.SelectedItem as string : null;
        combo.Items.Clear();
        combo.Items.Add(Resources.Compare_All);
        foreach (var value in values.Distinct())
            combo.Items.Add(value);
        var index = selected is null ? -1 : combo.Items.IndexOf(selected);
        combo.SelectedIndex = Math.Max(index, 0);
    }

    // riadky podla filtrov v poradi programu; vybrana polozka ostane vybrana, ak este je v zozname
    private void Fill()
    {
        var selected = Selected;
        var rows = VisibleItems().ToList();
        dgvItems.DataSource = rows;

        var index = selected is null ? -1 : rows.IndexOf(selected);
        if (index >= 0)
            dgvItems.CurrentCell = dgvItems.Rows[index].Cells[cTitle.Index];
        ShowChanges();
        UpdateState();
    }

    private IEnumerable<CompareItem> VisibleItems()
    {
        var area = tscbArea.SelectedIndex > 0 ? tscbArea.SelectedItem as string : null;
        var station = tscbStation.SelectedIndex > 0 ? tscbStation.SelectedItem as string : null;
        return (_result?.Items ?? []).Where(item =>
            item.Kind switch
            {
                ChangeKind.Added => tsbAdded.Checked,
                ChangeKind.Removed => tsbRemoved.Checked,
                _ => tsbChanged.Checked
            }
            && (area is null || item.Area == area)
            && (station is null || item.Stations.Contains(station)));
    }

    private CompareItem? Selected => dgvItems.SelectedRows.Count > 0 ? dgvItems.SelectedRows[0].DataBoundItem as CompareItem : null;

    private void ShowChanges()
    {
        dgvChanges.DataSource = Selected?.Changes.ToList() ?? [];
        dgvChanges.ClearSelection();
    }

    private void UpdateState()
    {
        if (_busy)
            return;
        tsbRefresh.Enabled = _prepare is not null;
        tsbSave.Enabled = tsbPrint.Enabled = _result is { Items.Count: > 0 };
        tslStatus.Text = _result switch
        {
            null => Resources.Compare_Hint,
            _ when _stale => Resources.Compare_Stale,
            { Items.Count: 0 } => string.Format(CultureInfo.CurrentCulture, Resources.Compare_NoChanges, _result.OldName, _result.NewName),
            _ => string.Format(CultureInfo.CurrentCulture, Resources.Compare_Sources, _result.OldName, _result.NewName)
        };
    }

    private void Activate(CompareItem? item)
    {
        if (item?.Target is not null)
            ItemActivated?.Invoke(this, new CompareItemEventArgs(item));
    }

    private static string KindText(ChangeKind kind) => kind switch
    {
        ChangeKind.Added => Resources.Compare_KindAdded,
        ChangeKind.Removed => Resources.Compare_KindRemoved,
        _ => Resources.Compare_KindChanged
    };

    private bool HasStations => _result?.Items.Any(item => item.Stations.Count > 0) ?? false;

    private List<SheetColumn> SheetColumns()
    {
        List<SheetColumn> columns =
        [
            new("kind", Resources.Compare_ColumnKind),
            new("area", Resources.Compare_ColumnArea),
            new("title", Resources.Compare_ColumnTitle, SheetValueKind.Text)
        ];
        if (HasStations)
            columns.Add(new SheetColumn("station", Resources.Compare_ColumnStation));
        columns.Add(new SheetColumn("field", Resources.Compare_ColumnField));
        columns.Add(new SheetColumn("old", Resources.Compare_ColumnOld));
        columns.Add(new SheetColumn("new", Resources.Compare_ColumnNew));
        return columns;
    }

    /// <summary>
    /// Viditelne polozky ako tabulky: riadok = zmeneny udaj, udaje polozky sa opakuju (zoradenie a filter v Exceli).
    /// </summary>
    /// <param name="layout">Jeden zoznam, casti podla druhu zmeny alebo podla oblasti.</param>
    internal IReadOnlyList<Sheet> BuildSheets(int layout)
    {
        var columns = SheetColumns();
        var stations = HasStations;
        var items = VisibleItems().ToList();
        var groups = layout switch
        {
            LayoutKinds => items.GroupBy(item => item.Kind).OrderBy(group => group.Key).Select(group => (KindText(group.Key), group.ToList())),
            LayoutAreas => items.GroupBy(item => item.Area).Select(group => (group.Key, group.ToList())),
            _ => [(Resources.Compare_Title, items)]
        };
        return groups.Select(group => new Sheet(group.Item1, columns, group.Item2.SelectMany(item => Rows(item, stations)).ToList())).ToList();
    }

    private static IEnumerable<IReadOnlyList<string>> Rows(CompareItem item, bool stations)
    {
        var changes = item.Changes.Count > 0 ? item.Changes : [new FieldChange("", "", "")];
        foreach (var change in changes)
        {
            List<string> row = [KindText(item.Kind), item.Area, item.Title];
            if (stations)
                row.Add(item.Station);
            row.Add(change.Field);
            row.Add(change.Old);
            row.Add(change.New);
            yield return row;
        }
    }

    private string Subtitle => _result is null ? "" : string.Format(CultureInfo.CurrentCulture, Resources.Compare_Sources, _result.OldName, _result.NewName);

    private void dgvItems_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != cKind.Index || dgvItems.Rows[e.RowIndex].DataBoundItem is not CompareItem item)
            return;

        var icon = item.Kind switch
        {
            ChangeKind.Added => "add",
            ChangeKind.Removed => "delete",
            _ => "edit"
        };
        e.Value = IconImages.For(dgvItems, icon);
        dgvItems.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = KindText(item.Kind);
    }

    private void dgvItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            Activate(dgvItems.Rows[e.RowIndex].DataBoundItem as CompareItem);
    }

    private void dgvItems_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
            return;
        e.Handled = true;
        Activate(Selected);
    }

    private void dgvItems_SelectionChanged(object? sender, EventArgs e) => ShowChanges();

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_filling)
            Fill();
    }

    private void tsbCompare_Click(object? sender, EventArgs e) => CompareRequested?.Invoke(this, EventArgs.Empty);

    private async void tsbRefresh_Click(object? sender, EventArgs e)
    {
        if (_prepare is { } prepare)
            await CompareAsync(prepare);
    }

    private async void tsbSave_Click(object? sender, EventArgs e)
    {
        if (_result is null || FindForm() is not { } owner)
            return;
        await SheetExport.SaveAsync(owner, BuildSheets(LayoutKinds), Resources.Compare_Title);
    }

    private void tsbPrint_Click(object? sender, EventArgs e)
    {
        if (_result is null)
            return;
        var request = new SheetPrintRequest
        {
            Id = PrintId,
            Title = Resources.Compare_Title,
            Subtitle = Subtitle,
            Columns = SheetColumns(),
            Layouts = [Resources.Compare_LayoutList, Resources.Compare_LayoutKinds, Resources.Compare_LayoutAreas],
            Build = (layout, _) => BuildSheets(layout)
        };
        using var form = new FPrintSheet(request, _config, _saveConfig);
        form.ShowDialog(FindForm());
    }
}
