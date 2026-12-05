namespace ToolsCore.Iniss.Comparison;

/// <summary>
/// Porovnanie poloziek opisanych zoznamom udajov (<see cref="FieldValue" />): zmenene udaje dvoch opisov a polozky dvoch
/// zoznamov sparovane podla kluca.
/// </summary>
public static class EntityComparison
{
    /// <summary>
    /// Udaje, ktore sa lisia - v poradi noveho opisu, potom udaje, ktore ma len povodny.
    /// </summary>
    /// <param name="oldFields">Povodny opis.</param>
    /// <param name="newFields">Novy opis.</param>
    /// <param name="prefix">Predpona nazvu udaja (napr. „Varianta 2: “).</param>
    public static IReadOnlyList<FieldChange> Fields(IReadOnlyList<FieldValue> oldFields, IReadOnlyList<FieldValue> newFields, string prefix = "")
    {
        ArgumentNullException.ThrowIfNull(oldFields);
        ArgumentNullException.ThrowIfNull(newFields);

        var builder = new ChangeListBuilder(prefix);
        var olds = ToDictionary(oldFields);
        var news = ToDictionary(newFields);
        foreach (var field in news.Keys)
            builder.Add(field, olds.GetValueOrDefault(field), news[field]);
        foreach (var field in olds.Keys.Where(field => !news.ContainsKey(field)))
            builder.Add(field, olds[field], "");
        return builder.Changes;
    }

    /// <summary>
    /// Neprazdne udaje pridanej (<paramref name="added" />) alebo zrusenej polozky.
    /// </summary>
    public static IReadOnlyList<FieldChange> Whole(IReadOnlyList<FieldValue> fields, bool added, string prefix = "") =>
        added ? Fields([], fields, prefix) : Fields(fields, [], prefix);

    /// <summary>
    /// Polozky dvoch zoznamov sparovane podla kluca: pridane, zrusene a zmenene v poradi noveho zoznamu, zrusene na
    /// konci v poradi povodneho. Pri opakovanom kluci sa paruje v poradi vyskytu.
    /// </summary>
    /// <param name="area">Oblast poloziek (napr. „Kolaj“).</param>
    /// <param name="olds">Povodne polozky.</param>
    /// <param name="news">Nove polozky.</param>
    /// <param name="key">Kluc na sparovanie.</param>
    /// <param name="title">Nazov polozky vo vysledku.</param>
    /// <param name="describe">Opis polozky.</param>
    /// <param name="target">Ciel dvojkliku pre novu polozku; <see langword="null" /> = bez ciela.</param>
    /// <param name="stations">Stanice polozky (<see cref="CompareItem.Stations" />); <see langword="null" /> = ziadne.</param>
    public static IEnumerable<CompareItem> ByKey<T>(string area, IEnumerable<T> olds, IEnumerable<T> news, Func<T, string> key, Func<T, string> title,
        Func<T, IReadOnlyList<FieldValue>> describe, Func<T, object?>? target = null, Func<T, IReadOnlyList<string>>? stations = null)
    {
        ArgumentNullException.ThrowIfNull(olds);
        ArgumentNullException.ThrowIfNull(news);
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(describe);

        var oldList = olds.ToList();
        var remaining = new Dictionary<string, Queue<int>>(StringComparer.Ordinal);
        for (var i = 0; i < oldList.Count; i++)
        {
            var oldKey = key(oldList[i]);
            if (!remaining.TryGetValue(oldKey, out var indexes))
                remaining[oldKey] = indexes = new Queue<int>();
            indexes.Enqueue(i);
        }

        var paired = new bool[oldList.Count];
        var items = new List<CompareItem>();
        foreach (var item in news)
        {
            var goal = target?.Invoke(item);
            if (remaining.TryGetValue(key(item), out var queue) && queue.Count > 0)
            {
                var index = queue.Dequeue();
                paired[index] = true;
                var changes = Fields(describe(oldList[index]), describe(item));
                if (changes.Count > 0)
                    items.Add(new CompareItem(ChangeKind.Changed, area, title(item), changes) { Target = goal, Stations = stations?.Invoke(item) ?? [] });
            }
            else
                items.Add(new CompareItem(ChangeKind.Added, area, title(item), Whole(describe(item), added: true))
                    { Target = goal, Stations = stations?.Invoke(item) ?? [] });
        }

        for (var i = 0; i < oldList.Count; i++)
            if (!paired[i])
                items.Add(new CompareItem(ChangeKind.Removed, area, title(oldList[i]), Whole(describe(oldList[i]), added: false))
                    { Stations = stations?.Invoke(oldList[i]) ?? [] });
        return items;
    }

    // pri opakovanom nazve udaja plati prvy
    private static Dictionary<string, string> ToDictionary(IReadOnlyList<FieldValue> fields)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var field in fields)
            result.TryAdd(field.Field, field.Value);
        return result;
    }
}
