namespace ToolsCore.Iniss.Comparison;

/// <summary>
/// Udaj opisu polozky na porovnanie - text na zobrazenie; prazdny text = udaj chyba.
/// </summary>
/// <param name="Field">Nazov udaja.</param>
/// <param name="Value">Hodnota.</param>
public sealed record FieldValue(string Field, string Value);
