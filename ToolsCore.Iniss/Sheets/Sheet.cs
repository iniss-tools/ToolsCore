namespace ToolsCore.Iniss.Sheets;

/// <summary>
/// Tabulka hodnot na export (CSV, Excel) alebo tlac - hlavicka a riadky textov. Hodnoty su uz v tvare na zobrazenie
/// (cas <c>HH:mm</c>, datum <c>dd.MM.yyyy</c>); druh stlpca urcuje len zapis do Excelu a zarovnanie.
/// </summary>
public sealed class Sheet
{
    /// <summary>
    /// Vytvori tabulku; kazdy riadok musi mat hodnotu pre kazdy stlpec.
    /// </summary>
    /// <param name="title">Nazov tabulky (harok Excelu, nadpis casti pri tlaci).</param>
    /// <param name="columns">Stlpce.</param>
    /// <param name="rows">Riadky - hodnoty v poradi stlpcov.</param>
    public Sheet(string title, IReadOnlyList<SheetColumn> columns, IReadOnlyList<IReadOnlyList<string>> rows)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);

        for (var i = 0; i < rows.Count; i++)
        {
            if (rows[i].Count != columns.Count)
                throw new ArgumentException($"Row {i} has {rows[i].Count} values, expected {columns.Count}.", nameof(rows));
        }

        Title = title;
        Columns = columns;
        Rows = rows;
    }

    /// <summary>Nazov tabulky.</summary>
    public string Title { get; }

    /// <summary>Stlpce.</summary>
    public IReadOnlyList<SheetColumn> Columns { get; }

    /// <summary>Riadky - hodnoty v poradi stlpcov.</summary>
    public IReadOnlyList<IReadOnlyList<string>> Rows { get; }

    /// <summary>
    /// Tabulka zoradena podla stlpca (<see cref="SheetValueComparer" />); rovnake hodnoty ostanu v povodnom poradi,
    /// prazdne su vzdy na konci. Neznamy kluc vrati tabulku bez zmeny.
    /// </summary>
    /// <param name="key">Kluc stlpca.</param>
    /// <param name="descending">Zostupne.</param>
    public Sheet SortBy(string key, bool descending = false)
    {
        var index = Columns.ToList().FindIndex(column => column.Key == key);
        if (index < 0)
            return this;

        var comparer = new SheetValueComparer(Columns[index].Kind);
        var empty = Rows.Where(row => row[index].Length == 0);
        var filled = Rows.Where(row => row[index].Length > 0);
        var sorted = descending
            ? filled.OrderByDescending(row => row[index], comparer)
            : filled.OrderBy(row => row[index], comparer);
        return new Sheet(Title, Columns, sorted.Concat(empty).ToList());
    }

    /// <summary>
    /// Tabulka len so zadanymi stlpcami v zadanom poradi (vyber stlpcov na tlac); nezname kluce sa vynechaju.
    /// </summary>
    /// <param name="keys">Kluce stlpcov.</param>
    public Sheet Select(IEnumerable<string> keys)
    {
        var indexes = keys
            .Select(key => Columns.ToList().FindIndex(column => column.Key == key))
            .Where(index => index >= 0)
            .Distinct()
            .ToList();
        return new Sheet(Title,
            indexes.Select(index => Columns[index]).ToList(),
            Rows.Select(row => (IReadOnlyList<string>)indexes.Select(index => row[index]).ToList()).ToList());
    }
}
