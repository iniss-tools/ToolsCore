using ToolsCore.Forms.Print;
using ToolsCore.Iniss.Sheets;

namespace ToolsCore.Tests.Tools;

/// <summary>
/// Strankovanie tlace zoznamu - bez tlaciarne nad grafikou obrazka v jednotkach tlace (stotiny palca).
/// </summary>
[TestClass]
public class SheetPrintDocumentTests
{
    private static readonly SheetColumn[] Columns = [new("n", "Číslo", SheetValueKind.Number), new("t", "Príchod", SheetValueKind.Time)];

    private static Sheet Section(string title, int rows) =>
        new(title, Columns, Enumerable.Range(0, rows).Select(i => (IReadOnlyList<string>)[i.ToString(System.Globalization.CultureInfo.InvariantCulture), "08:00"]).ToList());

    private static IReadOnlyList<IReadOnlyList<(string Kind, int Section, int Row)>> Layout(params Sheet[] sections)
    {
        using var bitmap = new Bitmap(10, 10);
        using var g = Graphics.FromImage(bitmap);
        g.PageUnit = GraphicsUnit.Display;
        using var document = new SheetPrintDocument { Title = "Zoznam", Sections = sections };
        // A4 na vysku s okrajmi 1 palec
        return document.LayoutPages(g, new Rectangle(100, 100, 627, 969));
    }

    [TestMethod]
    public void DlhyZoznam_HlavickaNaKazdejStrane()
    {
        var pages = Layout(Section("", 200));

        Assert.IsGreaterThan(1, pages.Count);
        foreach (var page in pages)
            Assert.AreEqual("Header", page[0].Kind);
        var rows = pages.SelectMany(page => page).Where(block => block.Kind == "Row").Select(block => block.Row).ToList();
        CollectionAssert.AreEqual(Enumerable.Range(0, 200).ToList(), rows);
    }

    [TestMethod]
    public void NadpisCasti_NezostaneSamNaKonciStrany()
    {
        var pages = Layout(Section("Príchody", 200), Section("Odchody", 3));

        foreach (var page in pages)
        {
            var last = page[^1];
            Assert.AreNotEqual("SectionTitle", last.Kind);
            Assert.AreNotEqual("Header", last.Kind);
        }

        var title = pages.SelectMany(page => page).Single(block => block.Kind == "SectionTitle" && block.Section == 1);
        Assert.AreEqual(1, title.Section);
    }

    [TestMethod]
    public void PraznaCast_Poznamka()
    {
        var pages = Layout(Section("Príchody", 0));

        CollectionAssert.AreEqual(new[] { "SectionTitle", "Header", "Empty" }, pages[0].Select(block => block.Kind).ToArray());
    }
}
