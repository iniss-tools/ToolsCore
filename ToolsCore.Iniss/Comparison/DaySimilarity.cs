namespace ToolsCore.Iniss.Comparison;

/// <summary>
/// Podobnost dni jazdy dvoch variant vlaku (0 az 1). Pri obdobiach, ktore sa prekryvaju aspon 4 tyzdne, sa porovnaju
/// dni v spolocnom obdobi; inak (napr. grafikony dvoch rokov) podiel dni v tyzdni, ked varianta ide.
/// </summary>
public static class DaySimilarity
{
    private const int MinOverlapDays = 28;
    private const int MaxProfileDays = 800;

    /// <summary>
    /// Podobnost dni jazdy.
    /// </summary>
    /// <param name="oldDays">Dni povodnej varianty.</param>
    /// <param name="oldPeriod">Obdobie povodneho grafikonu (vlaku).</param>
    /// <param name="newDays">Dni novej varianty.</param>
    /// <param name="newPeriod">Obdobie noveho grafikonu (vlaku).</param>
    public static double Score(IReadOnlySet<DateOnly> oldDays, (DateOnly From, DateOnly To) oldPeriod,
        IReadOnlySet<DateOnly> newDays, (DateOnly From, DateOnly To) newPeriod)
    {
        ArgumentNullException.ThrowIfNull(oldDays);
        ArgumentNullException.ThrowIfNull(newDays);

        var from = oldPeriod.From > newPeriod.From ? oldPeriod.From : newPeriod.From;
        var to = oldPeriod.To < newPeriod.To ? oldPeriod.To : newPeriod.To;
        if (to.DayNumber - from.DayNumber + 1 >= MinOverlapDays)
        {
            var a = oldDays.Where(day => day >= from && day <= to).ToHashSet();
            var b = newDays.Where(day => day >= from && day <= to).ToHashSet();
            var union = a.Union(b).Count();
            return union == 0 ? 1 : (double)a.Intersect(b).Count() / union;
        }

        var pa = WeekProfile(oldDays, oldPeriod);
        var pb = WeekProfile(newDays, newPeriod);
        return 1 - pa.Zip(pb, (x, y) => Math.Abs(x - y)).Average();
    }

    /// <summary>
    /// Pre kazdy den v tyzdni podiel takych dni obdobia, ked varianta ide.
    /// </summary>
    internal static double[] WeekProfile(IReadOnlySet<DateOnly> days, (DateOnly From, DateOnly To) period)
    {
        var total = new int[7];
        var running = new int[7];
        // neobmedzene obdobie (napr. vlak bez datumov) - staci rozsah dni jazdy
        if (period.To.DayNumber - period.From.DayNumber > MaxProfileDays && days.Count > 0)
            period = (days.Min(), days.Max());
        var last = DateOnly.FromDayNumber(Math.Min(period.To.DayNumber, period.From.DayNumber + MaxProfileDays));
        for (var day = period.From; day <= last; day = day.AddDays(1))
        {
            var index = (int)day.DayOfWeek;
            total[index]++;
            if (days.Contains(day))
                running[index]++;
        }

        return total.Select((count, i) => count == 0 ? 0 : (double)running[i] / count).ToArray();
    }
}
