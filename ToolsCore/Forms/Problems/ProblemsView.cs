using System.ComponentModel;
using System.Globalization;
using ToolsCore.Icons;
using ToolsCore.Properties;

namespace ToolsCore.Forms.Problems;

/// <summary>
/// Panel Problemy v hlavnom okne (GVDEditor, GVXEditor, RawBankEditor) ako Zoznam chyb vo Visual Studiu: filtre
/// zavaznosti s poctom, akcie nad vybranym problemom (Prejst na miesto, Opravit, dalsie tlacidla programu), priebeh,
/// stav a hladanie v texte riadkov. Stlpce (zavaznost, Kod, Popis, Riesenie, Umiestnenie) su vo vsetkych programoch
/// rovnake, obsah dodava program (<see cref="ShowProblems{T}" />); zoznam sa obnovuje sam, preto panel nema tlacidlo na
/// obnovenie. Vybrany problem ostane vybrany, ak je v novom zozname problem s rovnakym <see cref="IProblemRow.Key" />.
/// </summary>
public partial class ProblemsView : UserControl
{
    private List<IProblemRow> _rows = [];
    private Func<IEnumerable<IProblemRow>, object> _bind = rows => rows.ToList();
    private bool _canNavigate;
    private bool _canFix;
    private bool _filling;

    /// <summary>
    /// Novy prazdny panel.
    /// </summary>
    public ProblemsView()
    {
        InitializeComponent();
        dgvProblems.AutoGenerateColumns = false;
        tstbSearch.HintText = Resources.Problems_SearchHint;
        Fill();
    }

    /// <summary>
    /// Pouzivatel chce prejst na miesto problemu (tlacidlo, dvojklik alebo Enter, ak je akcia zapnuta).
    /// </summary>
    public event EventHandler<ProblemEventArgs>? NavigateRequested;

    /// <summary>
    /// Pouzivatel chce opravit problem (tlacidlo; dvojklik alebo Enter, ak panel nema Prejst na miesto).
    /// </summary>
    public event EventHandler<ProblemEventArgs>? FixRequested;

    /// <summary>
    /// Tabulka problemov (sirky a poradie stlpcov si pamata hlavne okno, kontextovu ponuku dava program).
    /// </summary>
    public DataGridView Grid => dgvProblems;

    /// <summary>
    /// Tlacidlo Prejst na miesto (popis so skratkou prikazu programu).
    /// </summary>
    public ToolStripButton NavigateButton => tsbNavigate;

    /// <summary>
    /// Tlacidlo Opravit (popis so skratkou prikazu programu).
    /// </summary>
    public ToolStripButton FixButton => tsbFix;

    /// <summary>
    /// Panel ma akciu Prejst na miesto - tlacidlo a dvojklik.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool CanNavigate
    {
        get => _canNavigate;
        set
        {
            _canNavigate = value;
            tsbNavigate.Available = value;
            UpdateActions();
        }
    }

    /// <summary>
    /// Panel ma akciu Opravit - tlacidlo, dvojklik len bez <see cref="CanNavigate" />.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool CanFix
    {
        get => _canFix;
        set
        {
            _canFix = value;
            tsbFix.Available = value;
            UpdateActions();
        }
    }

    /// <summary>
    /// Ci sa da prejst na miesto vybraneho problemu; <see langword="null" /> = vzdy. Po zmene podmienky volat
    /// <see cref="UpdateActions" />.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<IProblemRow, bool>? NavigateEnabled { get; set; }

    /// <summary>
    /// Ci sa da opravit vybrany problem (napr. vysledok nezastaral); <see langword="null" /> = vzdy. Po zmene podmienky
    /// volat <see cref="UpdateActions" />.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<IProblemRow, bool>? FixEnabled { get; set; }

    /// <summary>
    /// Text za akciami (napr. ci vysledok obsahuje overenie kodom servera).
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string StatusText
    {
        get => tslStatus.Text ?? "";
        set => tslStatus.Text = value;
    }

    /// <summary>
    /// Vybrany problem; <see langword="null" /> = ziadny.
    /// </summary>
    public IProblemRow? Selected => dgvProblems.SelectedRows.Count > 0 ? dgvProblems.SelectedRows[0].DataBoundItem as IProblemRow : null;

    /// <summary>
    /// Vsetky problemy (aj skryte filtrom a hladanim) v poradi zoznamu.
    /// </summary>
    public IReadOnlyList<IProblemRow> Rows => _rows;

    /// <summary>
    /// Pocet problemov podla zavaznosti (aj skrytych filtrom a hladanim).
    /// </summary>
    public int Count(ProblemSeverity severity) => _rows.Count(row => row.Severity == severity);

    /// <summary>
    /// Problemy programu maju navrh riesenia - stlpec Riesenie. Bez neho sa stlpec odstrani (neukaze sa ani v ponuke
    /// stlpcov); nastavit hned po vytvoreni panela, pred pripojenim pamate stlpcov.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool HasSolution
    {
        get => dgvProblems.Columns.Contains(cSolution);
        set
        {
            if (value == HasSolution)
                return;
            if (value)
                dgvProblems.Columns.Insert(cLocation.Index, cSolution);
            else
                dgvProblems.Columns.Remove(cSolution);
        }
    }

    /// <summary>
    /// Prida tlacidlo programu za akcie Prejst na miesto a Opravit.
    /// </summary>
    public void AddAction(ToolStripItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        tsProblems.Items.Insert(tsProblems.Items.IndexOf(tspbProgress), item);
    }

    /// <summary>
    /// Ukaze problemy zoradene podla zavaznosti (rovnako zavazne v poradi programu). Filtre, hladanie a vybrany
    /// problem ostanu.
    /// </summary>
    public void ShowProblems<T>(IEnumerable<T> rows) where T : class, IProblemRow
    {
        ArgumentNullException.ThrowIfNull(rows);
        _rows = [.. rows.OrderBy(row => row.Severity)];
        _bind = visible => visible.Cast<T>().ToList();
        Fill();
    }

    /// <summary>
    /// Prazdny zoznam (ziadne alebo ine udaje).
    /// </summary>
    public void Clear()
    {
        _rows = [];
        Fill();
    }

    /// <summary>
    /// Priebeh dlhsej kontroly v percentach; <see langword="null" /> = skryty.
    /// </summary>
    public void ShowProgress(int? percent)
    {
        tspbProgress.Visible = percent is not null;
        if (percent is { } value)
            tspbProgress.Value = Math.Clamp(value, 0, 100);
    }

    /// <summary>
    /// Povoli akcie podla vybraneho problemu a podmienok programu (<see cref="NavigateEnabled" />, <see cref="FixEnabled" />).
    /// </summary>
    public void UpdateActions()
    {
        var row = Selected;
        tsbNavigate.Enabled = row is not null && CanRun(NavigateEnabled, row);
        tsbFix.Enabled = row is not null && CanRun(FixEnabled, row);
    }

    private static bool CanRun(Func<IProblemRow, bool>? enabled, IProblemRow row) => enabled?.Invoke(row) ?? true;

    // riadky podla hladania a filtrov; pocty na filtroch su po hladani, vybrany problem a posunutie zoznamu ostanu
    private void Fill()
    {
        var selected = Selected?.Key;
        var first = dgvProblems.FirstDisplayedScrollingRowIndex;
        var found = _rows.Where(Matches).ToList();
        tsbErrors.Text = string.Format(CultureInfo.CurrentCulture, Resources.Problems_Errors, found.Count(row => row.Severity == ProblemSeverity.Error));
        tsbWarnings.Text = string.Format(CultureInfo.CurrentCulture, Resources.Problems_Warnings,
            found.Count(row => row.Severity == ProblemSeverity.Warning));
        tsbInfos.Text = string.Format(CultureInfo.CurrentCulture, Resources.Problems_Infos, found.Count(row => row.Severity == ProblemSeverity.Info));

        var visible = found.Where(PassesFilter).ToList();
        _filling = true;
        try
        {
            dgvProblems.DataSource = _bind(visible);
            if (first > 0 && visible.Count > 0)
                dgvProblems.FirstDisplayedScrollingRowIndex = Math.Min(first, visible.Count - 1);

            var index = selected is null ? -1 : visible.FindIndex(row => Equals(row.Key, selected));
            if (index >= 0 && dgvProblems.Columns.GetFirstColumn(DataGridViewElementStates.Visible) is { } column)
                dgvProblems.CurrentCell = dgvProblems.Rows[index].Cells[column.Index];
            else
                dgvProblems.ClearSelection();
        }
        finally
        {
            _filling = false;
        }

        UpdateActions();
    }

    // v textoch vsetkych stlpcov, bez diakritiky aj v slovencine a cestine - ich triedenie ma c a č ako rozne pismena,
    // invariantne ako c s makcenom
    private bool Matches(IProblemRow row)
    {
        var query = tstbSearch.Text?.Trim() ?? "";
        return query.Length == 0 || new[] { row.Code, row.Description, row.Solution, row.Location }.Any(text =>
            CultureInfo.InvariantCulture.CompareInfo.IndexOf(text, query, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0);
    }

    private bool PassesFilter(IProblemRow row) => row.Severity switch
    {
        ProblemSeverity.Error => tsbErrors.Checked,
        ProblemSeverity.Warning => tsbWarnings.Checked,
        _ => tsbInfos.Checked
    };

    private void Navigate(IProblemRow? row)
    {
        if (row is not null && _canNavigate && CanRun(NavigateEnabled, row))
            NavigateRequested?.Invoke(this, new ProblemEventArgs(row));
    }

    private void Fix(IProblemRow? row)
    {
        if (row is not null && _canFix && CanRun(FixEnabled, row))
            FixRequested?.Invoke(this, new ProblemEventArgs(row));
    }

    // dvojklik a Enter: prejst na miesto, ak to panel vie, inak opravit
    private void Activate(IProblemRow? row)
    {
        if (_canNavigate)
            Navigate(row);
        else
            Fix(row);
    }

    private void dgvProblems_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != cSeverity.Index || dgvProblems.Rows[e.RowIndex].DataBoundItem is not IProblemRow row)
            return;

        var (icon, tip) = row.Severity switch
        {
            ProblemSeverity.Error => ("status-error", Resources.Problems_Error),
            ProblemSeverity.Warning => ("status-warning", Resources.Problems_Warning),
            _ => ("status-info", Resources.Problems_Info)
        };
        e.Value = IconImages.For(dgvProblems, icon);
        dgvProblems.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = tip;
    }

    private void dgvProblems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            Activate(dgvProblems.Rows[e.RowIndex].DataBoundItem as IProblemRow);
    }

    // pravy klik vyberie riadok - kontextova ponuka programu plati pre neho
    private void dgvProblems_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
            dgvProblems.CurrentCell = dgvProblems.Rows[e.RowIndex].Cells[e.ColumnIndex];
    }

    private void dgvProblems_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Modifiers != Keys.None)
            return;
        e.Handled = true;
        Activate(Selected);
    }

    private void dgvProblems_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_filling)
            UpdateActions();
    }

    private void Filter_Changed(object? sender, EventArgs e) => Fill();

    private void tsbNavigate_Click(object? sender, EventArgs e) => Navigate(Selected);

    private void tsbFix_Click(object? sender, EventArgs e) => Fix(Selected);
}
