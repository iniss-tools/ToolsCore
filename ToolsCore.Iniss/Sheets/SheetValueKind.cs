namespace ToolsCore.Iniss.Sheets;

/// <summary>
/// Druh hodnot stlpca tabulky - urcuje zapis bunky do Excelu, zarovnanie pri tlaci a triedenie.
/// </summary>
public enum SheetValueKind
{
    /// <summary>Text - zapisuje sa vzdy ako text.</summary>
    Text,

    /// <summary>Cele cislo - bunka v kanonickom tvare (bez nul na zaciatku) ide do Excelu ako cislo.</summary>
    Number,

    /// <summary>Cas <c>HH:mm</c> - do Excelu ako cas, ine hodnoty (napr. <c>06:20 +1</c>) ako text.</summary>
    Time,

    /// <summary>Datum <c>dd.MM.yyyy</c> - do Excelu ako datum, ine hodnoty ako text.</summary>
    Date
}
