using System.Globalization;
using System.Reflection;
using ToolsCore.Forms.Problems;
using ToolsCore.Properties;

namespace ToolsCore.Tests.Forms;

/// <summary>
/// Spolocny panel Problemy bez hlavneho okna: poradie a filtre zavaznosti s poctom, hladanie, vybrany problem po obnove
/// zoznamu a akcie nad vybranym problemom.
/// </summary>
[STATestClass]
public class ProblemsViewTests
{
    private sealed record Row(ProblemSeverity Severity, string Description, string Id, string Location = "") : IProblemRow
    {
        public object Key => Id;

        public string Code => "Code" + Id;

        public string Solution => "";
    }

    private static readonly List<Row> Rows =
    [
        new(ProblemSeverity.Info, "Skupina je prázdna", "i", @"SK\Reklama"), new(ProblemSeverity.Warning, "Zvuk nie je v banke", "w"),
        new(ProblemSeverity.Error, "Chýba súbor lavička.wav", "e1"), new(ProblemSeverity.Error, "Chýba súbor stanica.wav", "e2")
    ];

    private static ProblemsView View()
    {
        var view = new ProblemsView();
        view.CreateControl();
        return view;
    }

    private static T Field<T>(ProblemsView view, string name) =>
        (T)typeof(ProblemsView).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(view)!;

    private static List<string> Ids(ProblemsView view) => view.Grid.Rows.Cast<DataGridViewRow>().Select(row => ((Row)row.DataBoundItem!).Id).ToList();

    private static void Select(ProblemsView view, int index) => view.Grid.CurrentCell = view.Grid.Rows[index].Cells[1];

    [TestMethod]
    public void Zoznam_ChybyPrveAFiltreSPoctom()
    {
        using var view = View();

        view.ShowProblems(Rows);

        CollectionAssert.AreEqual(new[] { "e1", "e2", "w", "i" }, Ids(view));
        var errors = Field<ToolStripButton>(view, "tsbErrors");
        Assert.AreEqual(string.Format(CultureInfo.CurrentCulture, Resources.Problems_Errors, 2), errors.Text);
        Assert.AreEqual(string.Format(CultureInfo.CurrentCulture, Resources.Problems_Infos, 1), Field<ToolStripButton>(view, "tsbInfos").Text);

        errors.Checked = false;

        CollectionAssert.AreEqual(new[] { "w", "i" }, Ids(view));
        Assert.AreEqual(2, view.Count(ProblemSeverity.Error), "pocet ostava aj pre skryte");
    }

    [TestMethod]
    public void Hladanie_BezVelkostiPismenADiakritikyAPoctyNajdenych()
    {
        using var view = View();
        view.ShowProblems(Rows);

        Field<ToolStripItem>(view, "tstbSearch").Text = "LAVICKA";

        CollectionAssert.AreEqual(new[] { "e1" }, Ids(view));
        Assert.AreEqual(string.Format(CultureInfo.CurrentCulture, Resources.Problems_Errors, 1), Field<ToolStripButton>(view, "tsbErrors").Text);
        Assert.AreEqual(string.Format(CultureInfo.CurrentCulture, Resources.Problems_Warnings, 0), Field<ToolStripButton>(view, "tsbWarnings").Text);
        Assert.AreEqual(4, view.Rows.Count, "hladanie zoznam nemeni");

        Field<ToolStripItem>(view, "tstbSearch").Text = "reklama";

        CollectionAssert.AreEqual(new[] { "i" }, Ids(view), "hlada aj v umiestneni");
    }

    [TestMethod]
    public void Stlpce_RovnakeVsetkymProgramomBezRieseniaSaOdstrani()
    {
        using var view = View();

        CollectionAssert.AreEqual(new[] { "cSeverity", "cCode", "cDescription", "cSolution", "cLocation" },
            view.Grid.Columns.Cast<DataGridViewColumn>().Select(column => column.Name).ToList());
        Assert.IsFalse(string.IsNullOrEmpty(view.Grid.Columns["cSeverity"]!.ToolTipText), "nazov v ponuke stlpcov");

        view.HasSolution = false;

        Assert.IsFalse(view.Grid.Columns.Contains("cSolution"));
        view.ShowProblems(Rows);
        Assert.AreEqual("Chýba súbor lavička.wav", view.Grid.Rows[0].Cells["cDescription"].FormattedValue);
    }

    [TestMethod]
    public void Obnova_VybranyProblemOstanePodlaKluca()
    {
        using var view = View();
        view.ShowProblems(Rows);
        Select(view, 2);
        Assert.AreEqual("w", ((Row)view.Selected!).Id);

        view.ShowProblems(Rows.Select(row => row with { Description = row.Description + " (nove)" }).ToList());

        Assert.AreEqual("w", ((Row)view.Selected!).Id, "novy riadok s rovnakym klucom");

        view.ShowProblems(Rows.Where(row => row.Id != "w").ToList());

        Assert.IsNull(view.Selected, "problem uz nie je");
    }

    [TestMethod]
    public void Akcie_DvojklikPrejdeNaMiestoInakOpravi()
    {
        using var view = View();
        view.ShowProblems(Rows);
        var navigated = new List<string>();
        var fixedRows = new List<string>();
        view.NavigateRequested += (_, e) => navigated.Add(((Row)e.Row).Id);
        view.FixRequested += (_, e) => fixedRows.Add(((Row)e.Row).Id);
        view.CanFix = true;
        Select(view, 0);

        Enter(view);

        CollectionAssert.AreEqual(new[] { "e1" }, fixedRows, "bez Prejst na miesto Enter opravi");

        view.CanNavigate = true;
        Enter(view);

        CollectionAssert.AreEqual(new[] { "e1" }, navigated);
        Assert.HasCount(1, fixedRows);
    }

    [TestMethod]
    public void Akcie_PodmienkaProgramuZakazeTlacidlo()
    {
        using var view = View();
        view.ShowProblems(Rows);
        view.CanFix = true;
        var fixedRows = 0;
        view.FixRequested += (_, _) => fixedRows++;
        Assert.IsFalse(view.FixButton.Enabled, "bez vyberu");

        Select(view, 0);
        Assert.IsTrue(view.FixButton.Enabled);

        view.FixEnabled = _ => false;
        view.UpdateActions();
        view.FixButton.PerformClick();

        Assert.IsFalse(view.FixButton.Enabled);
        Assert.AreEqual(0, fixedRows);
    }

    private static void Enter(ProblemsView view) =>
        typeof(ProblemsView).GetMethod("dgvProblems_KeyDown", BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(view, [view.Grid, new KeyEventArgs(Keys.Enter)]);
}
