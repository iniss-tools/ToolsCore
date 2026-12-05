using ToolsCore.Iniss.Sheets;

namespace ToolsCore.Tests.Sheets;

/// <summary>
/// Triedenie hodnot tabulky na tlac podla druhu stlpca.
/// </summary>
[TestClass]
public class SheetValueComparerTests
{
    [TestMethod]
    [DataRow(SheetValueKind.Number, "611", "3101")]
    [DataRow(SheetValueKind.Text, "R 611", "R 3101")]
    [DataRow(SheetValueKind.Text, "3611 v2", "3611 v10")]
    [DataRow(SheetValueKind.Text, "Bratislava", "košice")]
    [DataRow(SheetValueKind.Time, "9:05", "10:00")]
    [DataRow(SheetValueKind.Time, "23:50", "00:10 +1")]
    [DataRow(SheetValueKind.Date, "31.12.2025", "1.1.2026")]
    [DataRow(SheetValueKind.Time, "06:20", "")]
    public void Compare_PrvaHodnotaJePred(SheetValueKind kind, string first, string second)
    {
        var comparer = new SheetValueComparer(kind);

        Assert.IsLessThan(0, comparer.Compare(first, second));
        Assert.IsGreaterThan(0, comparer.Compare(second, first));
    }

    [TestMethod]
    public void SortBy_ZostupnePrazdneNaKonci()
    {
        var sheet = new Sheet("x", [new SheetColumn("t", "Čas", SheetValueKind.Time), new SheetColumn("n", "Číslo")],
        [
            ["", "a"],
            ["08:00", "b"],
            ["23:10", "c"],
            ["00:05 +1", "d"],
            ["08:00", "e"]
        ]);

        var sorted = sheet.SortBy("t", descending: true);

        CollectionAssert.AreEqual(new[] { "d", "c", "b", "e", "a" }, sorted.Rows.Select(r => r[1]).ToArray());
    }
}
