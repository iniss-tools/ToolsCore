namespace ToolsCore.Iniss.Comparison;

/// <summary>
/// Zmeneny udaj polozky - texty na zobrazenie; prazdny text = udaj chyba.
/// </summary>
/// <param name="Field">Nazov udaja (napr. „Prichod“, „Varianta 2: Kolaj“).</param>
/// <param name="Old">Povodna hodnota.</param>
/// <param name="New">Nova hodnota.</param>
public sealed record FieldChange(string Field, string Old, string New);
