using ToolsCore.Iniss.Comparison;

namespace ToolsCore.Tests.Comparison;

/// <summary>
/// Parovanie prvkov podla skore a podobnost dni variant.
/// </summary>
[TestClass]
public class PairingTests
{
    private static readonly (DateOnly, DateOnly) Year2026 = (new DateOnly(2025, 12, 14), new DateOnly(2026, 12, 12));
    private static readonly (DateOnly, DateOnly) Year2027 = (new DateOnly(2026, 12, 13), new DateOnly(2027, 12, 11));

    [TestMethod]
    public void Match_NajpodobnejsieDvojicePrve()
    {
        int[] olds = [10, 20, 30];
        int[] news = [31, 11, 50];

        var pairs = Pairing.Match(olds, news, (a, b) => -Math.Abs(a - b), minScore: -5);

        CollectionAssert.AreEqual(new[] { (2, 0), (0, 1) }, pairs.ToArray());
    }

    [TestMethod]
    public void Match_RovnakeSkoreRozhodnePoradie()
    {
        string[] olds = ["a", "a"];
        string[] news = ["a", "a"];

        var pairs = Pairing.Match(olds, news, (_, _) => 1);

        CollectionAssert.AreEqual(new[] { (0, 0), (1, 1) }, pairs.ToArray());
    }

    [TestMethod]
    public void Score_PrekryteObdobiaPorovnajuDni()
    {
        var weekdays = Days(Year2026, day => day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday));
        var weekend = Days(Year2026, day => day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday);
        var all = Days(Year2026, _ => true);

        Assert.AreEqual(1, DaySimilarity.Score(weekdays, Year2026, weekdays, Year2026), 1e-9);
        Assert.AreEqual(0, DaySimilarity.Score(weekdays, Year2026, weekend, Year2026), 1e-9);
        Assert.AreEqual(5.0 / 7, DaySimilarity.Score(weekdays, Year2026, all, Year2026), 0.01);
    }

    [TestMethod]
    public void Score_RozneRokyPorovnajuDniVTyzdni()
    {
        var weekdays2026 = Days(Year2026, day => day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday));
        var weekdays2027 = Days(Year2027, day => day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday));
        var weekend2027 = Days(Year2027, day => day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday);

        var same = DaySimilarity.Score(weekdays2026, Year2026, weekdays2027, Year2027);
        var other = DaySimilarity.Score(weekdays2026, Year2026, weekend2027, Year2027);

        Assert.AreEqual(1, same, 1e-9);
        Assert.AreEqual(0, other, 1e-9);
    }

    [TestMethod]
    public void WeekProfile_NeobmedzeneObdobiePodlaDniJazdy()
    {
        var days = Days(Year2026, day => day.DayOfWeek == DayOfWeek.Monday);

        var profile = DaySimilarity.WeekProfile(days, (DateOnly.MinValue, DateOnly.MaxValue));

        Assert.AreEqual(1, profile[(int)DayOfWeek.Monday], 1e-9);
        Assert.AreEqual(0, profile[(int)DayOfWeek.Tuesday], 1e-9);
    }

    private static HashSet<DateOnly> Days((DateOnly From, DateOnly To) period, Func<DateOnly, bool> runs)
    {
        var days = new HashSet<DateOnly>();
        for (var day = period.From; day <= period.To; day = day.AddDays(1))
            if (runs(day))
                days.Add(day);
        return days;
    }
}
