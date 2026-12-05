namespace ToolsCore.Iniss.Comparison;

/// <summary>
/// Vysledok porovnania dvoch zdrojov udajov.
/// </summary>
/// <param name="OldName">Popis povodnych udajov (napr. grafikon a obdobie).</param>
/// <param name="NewName">Popis novych udajov.</param>
/// <param name="Items">Zmenene polozky v poradi programu.</param>
public sealed record CompareResult(string OldName, string NewName, IReadOnlyList<CompareItem> Items);
