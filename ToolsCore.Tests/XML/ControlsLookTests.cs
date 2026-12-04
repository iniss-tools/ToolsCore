using System.Xml.Linq;
using ExControls;
using ToolsCore.Tools;
using ToolsCore.XML;

namespace ToolsCore.Tests.XML;

/// <summary>
/// Vzhlad ovladacich prvkov: systemova volba necha svetlu schemu kreslit Windows a tmavej da vzhlad verzie Windows,
/// pevne volby platia v oboch schemach; volba sa uklada v subore schem vlastnym klucom a tema ExControls ju prevezme
/// spolu s akcentom zo schemy.
/// </summary>
[TestClass]
public class ControlsLookTests
{
    private ControlsLook _previous;

    [TestInitialize]
    public void Remember() => _previous = GlobSettings.ControlsLook;

    [TestCleanup]
    public void Restore() => GlobSettings.ControlsLook = _previous;

    [TestMethod]
    public void Look_Systemovy_SvetlaKresliWindowsTmavaPodlaVerzieWindows()
    {
        var styles = Styles<Style>.CreateDefault();
        GlobSettings.ControlsLook = ControlsLook.System;

        Assert.AreEqual(ExLook.System, styles[StyleNames.Light].Look);
        Assert.IsTrue(styles[StyleNames.Light].ControlsDefaultStyle);
        Assert.AreEqual(ExTools.WindowsLook, styles[StyleNames.Dark].Look);
        Assert.IsFalse(styles[StyleNames.Dark].ControlsDefaultStyle);
    }

    [TestMethod]
    [DataRow(ControlsLook.Windows10, ExLook.Windows10)]
    [DataRow(ControlsLook.Windows11, ExLook.Windows11)]
    public void Look_PevnyVzhlad_PlatiVOboch(ControlsLook choice, ExLook expected)
    {
        var styles = Styles<Style>.CreateDefault();
        GlobSettings.ControlsLook = choice;

        Assert.AreEqual(expected, styles[StyleNames.Light].Look);
        Assert.AreEqual(expected, styles[StyleNames.Dark].Look);
        Assert.IsFalse(styles[StyleNames.Light].ControlsDefaultStyle);
    }

    [TestMethod]
    public void Look_PodlaVerzieWindows_AjVoSvetlejScheme()
    {
        GlobSettings.ControlsLook = ControlsLook.Windows;

        Assert.AreEqual(ExTools.WindowsLook, Styles<Style>.CreateDefault()[StyleNames.Light].Look);
    }

    [TestMethod]
    [DataRow(ControlsLook.Windows, "windows")]
    [DataRow(ControlsLook.Windows10, "windows10")]
    [DataRow(ControlsLook.Windows11, "windows11")]
    public void Subor_VzhladUlozenyKlucomANacitany(ControlsLook choice, string key)
    {
        var styles = Styles<Style>.CreateDefault();
        styles.ControlsLook = choice;

        var xml = styles.ToXml();

        Assert.AreEqual(key, (string?)xml.Attribute("controls"));
        Assert.AreEqual(choice, Styles<Style>.FromXml(XElement.Parse(xml.ToString())).ControlsLook);
        Assert.AreEqual(choice, new Styles<Style>(styles).ControlsLook, "kopia pre okno nastaveni");
    }

    [TestMethod]
    public void Subor_SystemovyVzhlad_BezAtributuAStarySuborSystemovy()
    {
        var xml = Styles<Style>.CreateDefault().ToXml();

        Assert.IsNull(xml.Attribute("controls"));
        Assert.AreEqual(ControlsLook.System, Styles<Style>.FromXml(xml).ControlsLook);
    }

    [TestMethod]
    public void ToExTheme_VzhladAAkcentZoSchemy()
    {
        var styles = Styles<Style>.CreateDefault();
        GlobSettings.ControlsLook = ControlsLook.Windows11;

        var light = styles[StyleNames.Light].ToExTheme();
        var dark = styles[StyleNames.Dark].ToExTheme();

        Assert.AreEqual(ExLook.Windows11, light.Look);
        Assert.AreEqual(Color.FromArgb(0, 103, 192).ToArgb(), light.AccentColor.ToArgb());
        Assert.AreEqual(Color.White.ToArgb(), light.AccentForeColor.ToArgb());
        Assert.AreEqual(Color.FromArgb(96, 205, 255).ToArgb(), dark.AccentColor.ToArgb());
        Assert.AreEqual(Color.Black.ToArgb(), dark.AccentForeColor.ToArgb());
    }
}
