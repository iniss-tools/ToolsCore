namespace ToolsCore.Iniss.Sheets;

/// <summary>
/// Stlpec tabulky na export alebo tlac.
/// </summary>
/// <param name="Key">Kluc stlpca (nemenny, napr. na ulozenie vyberu stlpcov tlace).</param>
/// <param name="Header">Hlavicka stlpca.</param>
/// <param name="Kind">Druh hodnot.</param>
public sealed record SheetColumn(string Key, string Header, SheetValueKind Kind = SheetValueKind.Text);
