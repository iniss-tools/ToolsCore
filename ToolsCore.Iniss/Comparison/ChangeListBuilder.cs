namespace ToolsCore.Iniss.Comparison;

/// <summary>
/// Zbiera zmenene udaje polozky - udaj s rovnakym textom sa nepridava.
/// </summary>
public sealed class ChangeListBuilder
{
    private readonly List<FieldChange> _changes = [];
    private readonly string _prefix;

    /// <summary>
    /// Novy zoznam; predpona sa da pred nazov kazdeho udaja (napr. „Varianta 2: “).
    /// </summary>
    public ChangeListBuilder(string prefix = "") => _prefix = prefix;

    /// <summary>Zmenene udaje.</summary>
    public IReadOnlyList<FieldChange> Changes => _changes;

    /// <summary>Ziadny udaj sa nezmenil.</summary>
    public bool IsEmpty => _changes.Count == 0;

    /// <summary>
    /// Prida udaj, ak sa text lisi (<see langword="null" /> = prazdny).
    /// </summary>
    public ChangeListBuilder Add(string field, string? oldValue, string? newValue)
    {
        oldValue ??= "";
        newValue ??= "";
        if (!string.Equals(oldValue, newValue, StringComparison.Ordinal))
            _changes.Add(new FieldChange(_prefix + field, oldValue, newValue));
        return this;
    }

    /// <summary>
    /// Prida zoznam hodnot (napr. trasu alebo jazyky), ak sa lisi poradie alebo obsah.
    /// </summary>
    public ChangeListBuilder AddList(string field, IEnumerable<string> oldValues, IEnumerable<string> newValues, string separator = ", ") =>
        Add(field, string.Join(separator, oldValues), string.Join(separator, newValues));

    /// <summary>
    /// Prida mnozinu hodnot (napr. dodatky alebo priznaky), ak sa lisi obsah - na poradi nezalezi, texty su zoradene.
    /// </summary>
    public ChangeListBuilder AddSet(string field, IEnumerable<string> oldValues, IEnumerable<string> newValues, string separator = ", ")
    {
        var oldSorted = oldValues.Distinct().Order(StringComparer.Ordinal).ToList();
        var newSorted = newValues.Distinct().Order(StringComparer.Ordinal).ToList();
        return oldSorted.SequenceEqual(newSorted, StringComparer.Ordinal) ? this : AddList(field, oldSorted, newSorted, separator);
    }

    /// <summary>
    /// Prevezme zmeny ineho zoznamu (napr. udaje varianty pod vlakom).
    /// </summary>
    public ChangeListBuilder AddRange(IEnumerable<FieldChange> changes)
    {
        foreach (var change in changes)
            _changes.Add(change with { Field = _prefix + change.Field });
        return this;
    }
}
