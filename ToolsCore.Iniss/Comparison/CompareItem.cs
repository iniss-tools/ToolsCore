namespace ToolsCore.Iniss.Comparison;

/// <summary>
/// Polozka vysledku porovnania - vlak alebo nastavenie s druhom zmeny a zmenenymi udajmi.
/// </summary>
/// <param name="Kind">Druh zmeny.</param>
/// <param name="Area">Oblast (napr. „Vlak“, „Kolaj“, „Dopravca“) - filter v paneli.</param>
/// <param name="Title">Nazov polozky (napr. „Os 3611“).</param>
/// <param name="Changes">Zmenene udaje; pri pridanej alebo zrusenej polozke jej hlavne udaje.</param>
public sealed record CompareItem(ChangeKind Kind, string Area, string Title, IReadOnlyList<FieldChange> Changes)
{
    /// <summary>
    /// Stanice, ktorych sa polozka tyka (GVXEditor: stanice grafikonu, cez ktore vlak ide, stanica nastavenia); prazdne =
    /// cely grafikon. Filter stanice v paneli ukaze polozky, ktore stanicu maju.
    /// </summary>
    public IReadOnlyList<string> Stations { get; init; } = [];

    /// <summary>Stanice do stlpca zoznamu.</summary>
    public string Station => string.Join(", ", Stations);

    /// <summary>
    /// Co otvori dvojklik (napr. vlak otvoreneho grafikonu); <see langword="null" /> = nic.
    /// </summary>
    public object? Target { get; init; }

    /// <summary>Strucny zoznam zmenenych udajov.</summary>
    public string Summary => string.Join(", ", Changes.Select(change => BaseField(change.Field)).Distinct());

    // „Varianta 2: Kolaj“ -> „Kolaj“ (zoznam v riadku nema opakovat varianty)
    private static string BaseField(string field)
    {
        var colon = field.LastIndexOf(": ", StringComparison.Ordinal);
        return colon >= 0 ? field[(colon + 2)..] : field;
    }
}
