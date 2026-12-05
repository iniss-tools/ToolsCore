using System.Globalization;
using ClosedXML.Excel;
using ToolsCore.Iniss.Sheets;

namespace ToolsCore.Tools;

/// <summary>
/// Zapis tabuliek <see cref="Sheet"/> do suboru .xlsx (ClosedXML, bez nainstalovaneho Excelu) - kazda tabulka na
/// vlastny harok, hlavicka v prvom riadku (tucne, ukotvena, s filtrom). Cisla, casy a datumy podla druhu stlpca idu
/// ako hodnoty Excelu, <see cref="XlsReader"/> ich precita spat v rovnakom tvare.
/// </summary>
public static class XlsxWriter
{
    // nazov harku: najviac 31 znakov bez []:*?/\
    private const int MaxSheetName = 31;
    private const double MinWidth = 6;
    private const double MaxWidth = 60;

    /// <summary>
    /// Ulozi tabulky do suboru .xlsx; existujuci subor prepise.
    /// </summary>
    /// <param name="sheets">Tabulky - harky v poradi.</param>
    /// <param name="path">Cesta k suboru.</param>
    public static void Save(IReadOnlyList<Sheet> sheets, string path)
    {
        ArgumentNullException.ThrowIfNull(sheets);

        using var workbook = new XLWorkbook();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var sheet in sheets)
            AddSheet(workbook.Worksheets.Add(SheetName(sheet.Title, names)), sheet);
        if (sheets.Count == 0)
            workbook.Worksheets.Add(SheetName("", names));
        workbook.SaveAs(path);
    }

    private static void AddSheet(IXLWorksheet worksheet, Sheet sheet)
    {
        for (var c = 0; c < sheet.Columns.Count; c++)
        {
            var column = sheet.Columns[c];
            worksheet.Cell(1, c + 1).Value = column.Header;
            for (var r = 0; r < sheet.Rows.Count; r++)
                SetValue(worksheet.Cell(r + 2, c + 1), sheet.Rows[r][c], column.Kind);

            var width = sheet.Rows.Select(row => row[c].Length).Prepend(column.Header.Length).Max() + 2;
            worksheet.Column(c + 1).Width = Math.Clamp(width, MinWidth, MaxWidth);
        }

        if (sheet.Columns.Count == 0)
            return;

        var header = worksheet.Range(1, 1, 1, sheet.Columns.Count);
        header.Style.Font.Bold = true;
        worksheet.SheetView.FreezeRows(1);
        worksheet.Range(1, 1, sheet.Rows.Count + 1, sheet.Columns.Count).SetAutoFilter();
    }

    /// <summary>
    /// Hodnota bunky podla druhu stlpca; hodnota, ktora sa neda bez straty previest (cislo s nulou na zaciatku,
    /// cas s <c>+1</c>), ostane textom.
    /// </summary>
    internal static void SetValue(IXLCell cell, string value, SheetValueKind kind)
    {
        switch (kind)
        {
            case SheetValueKind.Number when long.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number)
                                            && number.ToString(CultureInfo.InvariantCulture) == value:
                cell.Value = number;
                return;
            case SheetValueKind.Time when TimeOnly.TryParseExact(value, ["HH:mm", "H:mm"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var time):
                cell.Value = time.ToTimeSpan();
                cell.Style.NumberFormat.Format = "hh:mm";
                return;
            case SheetValueKind.Date when DateOnly.TryParseExact(value, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date):
                cell.Value = date.ToDateTime(TimeOnly.MinValue);
                cell.Style.NumberFormat.Format = "dd.mm.yyyy";
                return;
            default:
                cell.Value = value;
                return;
        }
    }

    /// <summary>
    /// Platny a jedinecny nazov harku z nazvu tabulky.
    /// </summary>
    internal static string SheetName(string title, HashSet<string> used)
    {
        var name = new string(title.Where(ch => ch is not ('[' or ']' or ':' or '*' or '?' or '/' or '\\')).ToArray()).Trim('\'', ' ');
        if (name.Length == 0)
            name = "Sheet";
        if (name.Length > MaxSheetName)
            name = name[..MaxSheetName];

        var unique = name;
        for (var i = 2; !used.Add(unique); i++)
        {
            var suffix = " (" + i.ToString(CultureInfo.InvariantCulture) + ")";
            unique = name[..Math.Min(name.Length, MaxSheetName - suffix.Length)] + suffix;
        }

        return unique;
    }
}
