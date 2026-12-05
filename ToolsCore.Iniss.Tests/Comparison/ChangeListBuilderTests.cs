using ToolsCore.Iniss.Comparison;

namespace ToolsCore.Tests.Comparison;

/// <summary>
/// Zbieranie zmenenych udajov polozky porovnania.
/// </summary>
[TestClass]
public class ChangeListBuilderTests
{
    [TestMethod]
    public void Add_RovnakyTextSaNepridava()
    {
        var builder = new ChangeListBuilder()
            .Add("Príchod", "08:10", "08:10")
            .Add("Odchod", null, "")
            .Add("Koľaj", "1", "2");

        Assert.HasCount(1, builder.Changes);
        Assert.AreEqual(new FieldChange("Koľaj", "1", "2"), builder.Changes[0]);
    }

    [TestMethod]
    public void AddSet_PoradieNezalezi()
    {
        var builder = new ChangeListBuilder()
            .AddSet("Dodatky", ["b", "a"], ["a", "b", "a"])
            .AddSet("Jazyky", ["SK"], ["SK", "EN"]);

        Assert.HasCount(1, builder.Changes);
        Assert.AreEqual(new FieldChange("Jazyky", "SK", "EN, SK"), builder.Changes[0]);
    }

    [TestMethod]
    public void AddRange_PredponaVariantyAZhrnutie()
    {
        var variant = new ChangeListBuilder().Add("Koľaj", "1", "2").Add("Príchod", "08:00", "08:05");
        var train = new ChangeListBuilder().Add("Koľaj", "1", "3");
        train.AddRange(new ChangeListBuilder("Varianta 2: ").AddRange(variant.Changes).Changes);

        var item = new CompareItem(ChangeKind.Changed, "Vlak", "Os 3611", train.Changes);

        Assert.AreEqual("Varianta 2: Príchod", item.Changes[2].Field);
        Assert.AreEqual("Koľaj, Príchod", item.Summary);
    }
}
