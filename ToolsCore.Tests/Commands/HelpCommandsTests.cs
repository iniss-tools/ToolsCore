using System.Globalization;
using ToolsCore.Commands;

namespace ToolsCore.Tests.Commands;

/// <summary>
/// Spolocne prikazy ponuky Pomocnik: texty v jazyku programu aj v strome skratiek bez hlavneho okna.
/// </summary>
[TestClass]
public class HelpCommandsTests
{
    [TestMethod]
    [DataRow("sk", "O programe|Skontrolovať aktualizácie|Otvoriť priečinok s logmi|Nahlásiť chybu|Navrhnúť funkciu")]
    [DataRow("cs", "O programu|Zkontrolovat aktualizace|Otevřít složku s logy|Nahlásit chybu|Navrhnout funkci")]
    public void All_TextyVJazykuProgramu(string culture, string expected)
    {
        var texts = InCulture(culture, () => HelpCommands.All.Select(command => command.Text).ToList());

        CollectionAssert.AreEqual(expected.Split('|'), texts);
    }

    [TestMethod]
    public void All_IdentifikatoryPrvkovSkratiek()
    {
        CollectionAssert.AreEqual(new[] { "InfoApp", "CheckUpdates", "ShowLogs", "ReportBug", "SuggestFeature" },
            HelpCommands.All.Select(command => command.Id).ToList());
        Assert.IsTrue(HelpCommands.All.All(command => command.DefaultKeys == Keys.None));
    }

    [TestMethod]
    [DataRow("sk", "Nahlásiť chybu")]
    [DataRow("cs", "Nahlásit chybu")]
    public void KeymapTree_BezHlavnehoOkna_UkazeTextyNieIdentifikatory(string culture, string reportBug)
    {
        // okno nastaveni bez prikazov hlavneho okna (napr. snimky dokumentacie) berie texty z katalogu
        var roots = InCulture(culture, () => KeymapTree.Build(HelpCommands.All, null, "Hlavné okno"));

        var nodes = roots.Single().Children;
        Assert.HasCount(HelpCommands.All.Count, nodes);
        Assert.AreEqual(reportBug, nodes.Single(node => node.Command?.Id == "ReportBug").Text);
        foreach (var node in nodes)
            Assert.AreNotEqual(node.Command!.Id, node.Text);
    }

    private static T InCulture<T>(string culture, Func<T> action)
    {
        var old = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
            return action();
        }
        finally
        {
            CultureInfo.CurrentUICulture = old;
        }
    }
}
