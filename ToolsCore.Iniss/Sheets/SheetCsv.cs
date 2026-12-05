namespace ToolsCore.Iniss.Sheets;

/// <summary>
/// Zapis tabulky <see cref="Sheet"/> ako CSV - hlavicka v prvom riadku, hodnoty s oddelovacom alebo uvodzovkami
/// v uvodzovkach (zdvojene). Cita ho spat <see cref="Tools.CsvStringReader"/> (import dat GVDEditora) aj Excel.
/// </summary>
public static class SheetCsv
{
    /// <summary>Oddelovac buniek suboru - Excel v slovenskom a ceskom prostredi ho otvori bez sprievodcu.</summary>
    public const char FileSeparator = ';';

    /// <summary>
    /// Ulozi tabulku do suboru CSV v UTF-8 s BOM (Excel podla neho spozna kodovanie) s oddelovacom
    /// <see cref="FileSeparator"/>.
    /// </summary>
    /// <param name="sheet">Tabulka.</param>
    /// <param name="path">Cesta k suboru.</param>
    public static void Save(Sheet sheet, string path) =>
        File.WriteAllText(path, ToText(sheet, FileSeparator), new UTF8Encoding(true));

    /// <summary>
    /// Text tabulky - riadky oddelene CRLF; tabulator ako oddelovac dava text do schranky (vlozenie do Excelu).
    /// </summary>
    /// <param name="sheet">Tabulka.</param>
    /// <param name="separator">Oddelovac buniek.</param>
    public static string ToText(Sheet sheet, char separator)
    {
        ArgumentNullException.ThrowIfNull(sheet);

        var text = new StringBuilder();
        AppendRow(text, sheet.Columns.Select(column => column.Header).ToList(), separator);
        foreach (var row in sheet.Rows)
            AppendRow(text, row, separator);
        return text.ToString();
    }

    private static void AppendRow(StringBuilder text, IReadOnlyList<string> values, char separator)
    {
        for (var i = 0; i < values.Count; i++)
        {
            if (i > 0)
                text.Append(separator);
            text.Append(Quote(values[i], separator));
        }

        text.Append("\r\n");
    }

    /// <summary>
    /// Hodnota bunky - konce riadkov citac nepozna (riadky deli skor ako uvodzovky), preto su z nich medzery;
    /// hodnota s oddelovacom, uvodzovkou na zaciatku alebo medzerou na okraji ide do uvodzoviek.
    /// </summary>
    internal static string Quote(string value, char separator)
    {
        value = value.Replace("\r\n", " ", StringComparison.Ordinal).Replace('\n', ' ').Replace('\r', ' ');
        var quote = value.Contains(separator, StringComparison.Ordinal)
                    || value.StartsWith('"')
                    || (value.Length > 0 && (char.IsWhiteSpace(value[0]) || char.IsWhiteSpace(value[^1])));
        return quote ? "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : value;
    }
}
