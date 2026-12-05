using ToolsCore.Iniss.Sheets;

namespace ToolsCore.Forms.Print;

/// <summary>
/// Zoznam na tlac v okne <see cref="FPrintSheet" />: vsetky stlpce, ktore program ponuka, rozlozenia (napr. jeden
/// zoznam alebo zvlast prichody a odchody) a volitelny den. Program vrati casti so vsetkymi stlpcami v poradi
/// programu; okno z nich vyberie stlpce a zoradi riadky.
/// </summary>
public sealed class SheetPrintRequest
{
    /// <summary>Identifikator zoznamu v konfiguracii (zapamatane stlpce, zoradenie, orientacia).</summary>
    public required string Id { get; init; }

    /// <summary>Nadpis tlace (da sa v okne zmenit).</summary>
    public required string Title { get; init; }

    /// <summary>Podnadpis - stanica, obdobie a pod.</summary>
    public string Subtitle { get; init; } = "";

    /// <summary>Vsetky stlpce v predvolenom poradi.</summary>
    public required IReadOnlyList<SheetColumn> Columns { get; init; }

    /// <summary>Kluce stlpcov, ktore sa predvolene netlacia.</summary>
    public IReadOnlyCollection<string> HiddenByDefault { get; init; } = [];

    /// <summary>Nazvy rozlozeni; najviac jedno = okno volbu neukaze.</summary>
    public IReadOnlyList<string> Layouts { get; init; } = [];

    /// <summary>Volba dna; <see langword="null" /> = zoznam nema den.</summary>
    public SheetPrintDay? Day { get; init; }

    /// <summary>
    /// Casti na tlac pre zvolene rozlozenie a den (<see langword="null" /> = bez obmedzenia dnom).
    /// </summary>
    public required Func<int, DateOnly?, IReadOnlyList<Sheet>> Build { get; init; }
}
