using ToolsCore.Iniss.Sheets;
using ToolsCore.Tools;

namespace ToolsCore.Tests.Tools;

/// <summary>
/// Zapis .xlsx cez ClosedXML - <see cref="XlsReader"/> (import dat) musi subor precitat spat v rovnakom tvare.
/// </summary>
[TestClass]
public class XlsxWriterTests
{
    private static Sheet Sample(string title) => new(title,
    [
        new SheetColumn("number", "Číslo", SheetValueKind.Number),
        new SheetColumn("arrival", "Príchod", SheetValueKind.Time),
        new SheetColumn("from", "Platnosť od", SheetValueKind.Date),
        new SheetColumn("name", "Názov")
    ],
    [
        ["3611", "06:20", "14.12.2025", "=SUM(A1)"],
        // hodnoty, ktore sa nedaju previest bez straty, ostanu textom
        ["0815", "23:10 +1", "", "Košice – Žilina"],
        ["R 611", "", "nie datum", ""]
    ]);

    [TestMethod]
    public void Save_XlsReaderPreciataSpatRovnako()
    {
        var path = Path.Combine(Path.GetTempPath(), "xlsxwriter-" + Guid.NewGuid() + ".xlsx");
        try
        {
            var sheet = Sample("Vlaky");
            XlsxWriter.Save([sheet, Sample("Druhý")], path);

            using var reader = new XlsReader(path);
            Assert.AreEqual(sheet.Rows.Count + 1, reader.RowCount);
            Assert.AreEqual(sheet.Columns.Count, reader.ColumnCount);
            for (var c = 0; c < sheet.Columns.Count; c++)
                Assert.AreEqual(sheet.Columns[c].Header, reader[0, c]);
            for (var r = 0; r < sheet.Rows.Count; r++)
                for (var c = 0; c < sheet.Columns.Count; c++)
                    Assert.AreEqual(sheet.Rows[r][c], reader[r + 1, c], $"riadok {r}, stlpec {c}");

            using var second = new XlsReader(path, 2);
            Assert.AreEqual("3611", second[1, 0]);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    [DataRow("Vlaky", "Vlaky")]
    [DataRow("Zmeny [A/B]: 1*2?", "Zmeny AB 12")]
    [DataRow("", "Sheet")]
    [DataRow("Porovnanie grafikonov stanice Veľká Ves", "Porovnanie grafikonov stanice V")]
    public void SheetName_PlatnyNazovHarku(string title, string expected)
    {
        Assert.AreEqual(expected, XlsxWriter.SheetName(title, []));
    }

    [TestMethod]
    public void SheetName_RovnakyNazov_DostaneCislo()
    {
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        Assert.AreEqual("Vlaky", XlsxWriter.SheetName("Vlaky", used));
        // Excel nerozlisuje velkost pismen v nazvoch harkov
        Assert.AreEqual("vlaky (2)", XlsxWriter.SheetName("vlaky", used));
    }
}
