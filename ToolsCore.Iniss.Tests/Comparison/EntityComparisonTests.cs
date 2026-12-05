using ToolsCore.Iniss.Comparison;

namespace ToolsCore.Tests.Comparison;

/// <summary>
/// Porovnanie poloziek podla kluca a zmenene udaje opisov.
/// </summary>
[TestClass]
public class EntityComparisonTests
{
    private sealed record Track(string Key, string Platform, string Sound);

    private static IReadOnlyList<FieldValue> Describe(Track track) => [new("Nástupište", track.Platform), new("Zvuk", track.Sound)];

    [TestMethod]
    public void ByKey_PridaneZruseneAZmenene()
    {
        Track[] olds = [new("1", "I", "k1"), new("2", "I", "k2"), new("3", "II", "k3")];
        Track[] news = [new("1", "I", "k1"), new("2", "II", "k2"), new("4", "III", "")];

        var items = EntityComparison.ByKey("Koľaj", olds, news, track => track.Key, track => track.Key, Describe, track => track).ToList();

        Assert.HasCount(3, items);
        Assert.AreEqual(ChangeKind.Changed, items[0].Kind);
        Assert.AreEqual("2", items[0].Title);
        CollectionAssert.AreEqual(new[] { new FieldChange("Nástupište", "I", "II") }, items[0].Changes.ToArray());
        Assert.AreSame(news[1], items[0].Target);

        Assert.AreEqual(ChangeKind.Added, items[1].Kind);
        CollectionAssert.AreEqual(new[] { new FieldChange("Nástupište", "", "III") }, items[1].Changes.ToArray());

        Assert.AreEqual(ChangeKind.Removed, items[2].Kind);
        Assert.AreEqual("3", items[2].Title);
        Assert.IsNull(items[2].Target);
    }

    [TestMethod]
    public void ByKey_OpakovanyKlucVPoradi()
    {
        Track[] olds = [new("1", "I", "a"), new("1", "I", "b")];
        Track[] news = [new("1", "I", "a")];

        var items = EntityComparison.ByKey("Koľaj", olds, news, track => track.Key, track => track.Key, Describe).ToList();

        Assert.HasCount(1, items);
        Assert.AreEqual(ChangeKind.Removed, items[0].Kind);
        Assert.AreEqual(new FieldChange("Zvuk", "b", ""), items[0].Changes[1]);
    }

    [TestMethod]
    public void Fields_UdajLenVPovodnom()
    {
        var changes = EntityComparison.Fields([new("A", "1"), new("B", "2")], [new("A", "1")], "Varianta 2: ");

        CollectionAssert.AreEqual(new[] { new FieldChange("Varianta 2: B", "2", "") }, changes.ToArray());
    }
}
