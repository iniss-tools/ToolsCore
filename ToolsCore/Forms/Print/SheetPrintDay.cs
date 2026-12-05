namespace ToolsCore.Forms.Print;

/// <summary>
/// Volba dna v okne tlace.
/// </summary>
/// <param name="Text">Popis volby (napr. „Len vlaky v deň“).</param>
/// <param name="Default">Predvoleny den.</param>
/// <param name="Required">Den je povinny (zoznam stanice v den) - volba sa neda vypnut.</param>
public sealed record SheetPrintDay(string Text, DateOnly Default, bool Required = false);
