namespace ToolsCore.Iniss.Comparison;

/// <summary>
/// Sparovanie dvoch zoznamov podla skore podobnosti: dvojice od najpodobnejsej, kazdy prvok najviac v jednej dvojici
/// (pri rovnakom skore rozhodne poradie v zoznamoch). Pouziva sa na varianty vlaku a vlaky s rovnakym cislom.
/// </summary>
public static class Pairing
{
    /// <summary>
    /// Dvojice indexov (povodny, novy); prvky bez dvojice v zozname nie su.
    /// </summary>
    /// <param name="oldItems">Povodne prvky.</param>
    /// <param name="newItems">Nove prvky.</param>
    /// <param name="score">Podobnost dvojice; vyssie = podobnejsie.</param>
    /// <param name="minScore">Dvojica s nizsim skore sa nesparuje.</param>
    public static IReadOnlyList<(int Old, int New)> Match<T>(IReadOnlyList<T> oldItems, IReadOnlyList<T> newItems, Func<T, T, double> score,
        double minScore = double.NegativeInfinity)
    {
        ArgumentNullException.ThrowIfNull(oldItems);
        ArgumentNullException.ThrowIfNull(newItems);
        ArgumentNullException.ThrowIfNull(score);

        var candidates = new List<(double Score, int Old, int New)>();
        for (var o = 0; o < oldItems.Count; o++)
            for (var n = 0; n < newItems.Count; n++)
            {
                var value = score(oldItems[o], newItems[n]);
                if (value >= minScore)
                    candidates.Add((value, o, n));
            }

        var usedOld = new HashSet<int>();
        var usedNew = new HashSet<int>();
        var pairs = new List<(int Old, int New)>();
        foreach (var (_, o, n) in candidates
                     .OrderByDescending(candidate => candidate.Score)
                     .ThenBy(candidate => Math.Abs(candidate.Old - candidate.New))
                     .ThenBy(candidate => candidate.Old))
        {
            if (usedOld.Contains(o) || usedNew.Contains(n))
                continue;
            usedOld.Add(o);
            usedNew.Add(n);
            pairs.Add((o, n));
        }

        return pairs.OrderBy(pair => pair.New).ToList();
    }
}
