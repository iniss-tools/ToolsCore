using ToolsCore.XML;

namespace ToolsCore.Tests;

/// <summary>
/// Schema podla rezimu Windows za behu programu: prepne sa len pri zapnutej volbe a len na inu schemu.
/// </summary>
[TestClass]
public class AppSessionTests
{
    private Style? _previous;

    [TestInitialize]
    public void Remember() => _previous = GlobSettings.UsingStyle;

    [TestCleanup]
    public void Restore() => GlobSettings.UsingStyle = _previous!;

    private static AppSession<ConfigBase, Style> Session(bool followSystem)
    {
        var styles = Styles<Style>.CreateDefault();
        styles.FollowSystem = followSystem;
        return new AppSession<ConfigBase, Style>(new ConfigBase(), styles, styles.Current(windowsDark: false));
    }

    [TestMethod]
    public void RezimWindows_SVolbou_PrepneSchemu()
    {
        var session = Session(followSystem: true);

        Assert.IsTrue(session.FollowSystem(windowsDark: true));
        Assert.AreEqual(StyleNames.Dark, session.UsingStyle.Name);
        Assert.AreSame(session.UsingStyle, GlobSettings.UsingStyle, "okna sa stylizuju podla globalnej schemy");

        Assert.IsTrue(session.FollowSystem(windowsDark: false));
        Assert.AreEqual(StyleNames.Light, session.UsingStyle.Name);
    }

    [TestMethod]
    public void RezimWindows_BezVolby_SchemuNemeni()
    {
        var session = Session(followSystem: false);
        var used = session.UsingStyle;

        Assert.IsFalse(session.FollowSystem(windowsDark: true));
        Assert.AreSame(used, session.UsingStyle);
    }

    [TestMethod]
    public void RezimWindows_RovnakaSchemaPreObaRezimy_NicNemeni()
    {
        var session = Session(followSystem: true);
        session.Styles.DarkScheme = StyleNames.Light;

        Assert.IsFalse(session.FollowSystem(windowsDark: true));
        Assert.AreEqual(StyleNames.Light, session.UsingStyle.Name);
    }

    [TestMethod]
    public void RezimWindows_PlatiUlozenyVyberSchem()
    {
        var session = Session(followSystem: true);
        // okno nastaveni meni kopiu schem - program ju prevezme az po ulozeni
        var copy = new Styles<Style>(session.Styles) { DarkScheme = StyleNames.Light };
        Assert.AreEqual(StyleNames.Light, copy.DarkScheme);

        Assert.IsTrue(session.FollowSystem(windowsDark: true));
        Assert.AreEqual(StyleNames.Dark, session.UsingStyle.Name);
    }
}
