namespace ToolsCore.Forms.Problems;

/// <summary>
/// Riadok panela Problemy. Stlpce su vo vsetkych programoch rovnake, program dodava len hodnoty.
/// </summary>
public interface IProblemRow
{
    /// <summary>
    /// Zavaznost - ikona v prvom stlpci, filter a poradie.
    /// </summary>
    ProblemSeverity Severity { get; }

    /// <summary>
    /// Ten isty problem v novom vysledku (porovnava sa <see cref="object.Equals(object, object)" />) - podla neho ostane
    /// problem vybrany aj po obnoveni zoznamu.
    /// </summary>
    object Key { get; }

    /// <summary>
    /// Kod druhu problemu (stlpec Kod) - stabilny nazov, pod ktorym druh popisuje dokumentacia programu.
    /// </summary>
    string Code { get; }

    /// <summary>
    /// Co je zle (stlpec Popis).
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Navrh riesenia (stlpec Riesenie); prazdny, ak program riesenia nema (<see cref="ProblemsView.HasSolution" />).
    /// </summary>
    string Solution { get; }

    /// <summary>
    /// Kde problem je (stlpec Umiestnenie) - vlak, tabula, subor…; prazdny = cele data programu.
    /// </summary>
    string Location { get; }
}
