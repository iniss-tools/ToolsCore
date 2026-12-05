using ToolsCore.Iniss.Sheets;
using ToolsCore.Iniss.Tools;

namespace ToolsCore.Tests.Sheets;

/// <summary>
/// Zapis tabulky do CSV - text musi citac importu precitat spat rovnako.
/// </summary>
[TestClass]
public class SheetCsvTests
{
    private static Sheet Sample() => new("Vlaky",
    [
        new SheetColumn("number", "Číslo", SheetValueKind.Number),
        new SheetColumn("route", "Všetky stanice"),
        new SheetColumn("limit", "Dátumové obmedzenie"),
        new SheetColumn("arrival", "Príchod", SheetValueKind.Time)
    ],
    [
        ["3611", "9900100,9900110", "ide v 1-5; nejde 24.12.", "06:20"],
        ["1921", "", "\"citát\" a; bodkočiarka", ""],
        ["0815", " medzera ", "riadok\r\nďalší", "23:59"]
    ]);

    [TestMethod]
    [DataRow(';')]
    [DataRow('\t')]
    [DataRow(',')]
    public void ToText_CitacPreciataSpatRovnako(char separator)
    {
        var sheet = Sample();

        var text = SheetCsv.ToText(sheet, separator);
        Assert.AreEqual(separator, CsvStringReader.DetectSeparator(text));
        var reader = new CsvStringReader(text, rowsep: separator);

        Assert.AreEqual(sheet.Rows.Count + 1, reader.RowCount);
        Assert.AreEqual(sheet.Columns.Count, reader.ColumnCount);
        for (var c = 0; c < sheet.Columns.Count; c++)
            Assert.AreEqual(sheet.Columns[c].Header, reader[0, c]);
        for (var r = 0; r < sheet.Rows.Count; r++)
            for (var c = 0; c < sheet.Columns.Count; c++)
                Assert.AreEqual(sheet.Rows[r][c].Replace("\r\n", " ", StringComparison.Ordinal), reader[r + 1, c], $"riadok {r}, stlpec {c}");
    }

    [TestMethod]
    public void Save_Utf8SBom()
    {
        var path = Path.Combine(Path.GetTempPath(), "sheetcsv-" + Guid.NewGuid() + ".csv");
        try
        {
            SheetCsv.Save(Sample(), path);

            var bytes = File.ReadAllBytes(path);
            CollectionAssert.AreEqual(new byte[] { 0xEF, 0xBB, 0xBF }, bytes.Take(3).ToArray());
            StringAssert.StartsWith(File.ReadAllText(path), "Číslo;Všetky stanice;");
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void Select_StlpceVZadanomPoradi()
    {
        var selected = Sample().Select(["arrival", "neznamy", "number"]);

        CollectionAssert.AreEqual(new[] { "arrival", "number" }, selected.Columns.Select(c => c.Key).ToArray());
        CollectionAssert.AreEqual(new[] { "06:20", "3611" }, selected.Rows[0].ToArray());
    }

    [TestMethod]
    public void Konstruktor_RiadokSInymPoctomHodnot_Chyba()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new Sheet("x", [new SheetColumn("a", "A")], [["1", "2"]]));
    }
}
