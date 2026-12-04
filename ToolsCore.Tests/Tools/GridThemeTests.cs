using ToolsCore.Tools;
using ToolsCore.XML;

namespace ToolsCore.Tests.Tools;

/// <summary>
/// Tabulka vo vzhladoch Windows 10 a 11: svetla schema s farbami z Windows ma hlavicky a prazdnu plochu ako Windows
/// (biele hlavicky, vybrany stlpec so svetlym nadychom zvyraznenia a textom hlavicky, plocha AppWorkspace), tmava schema
/// svoje farby.
/// </summary>
[STATestClass]
public class GridThemeTests
{
    private static readonly Styles<Style> Schemes = Styles<Style>.CreateDefault();
    private Style _previousStyle = null!;
    private ControlsLook _previousLook;

    [TestInitialize]
    public void Remember()
    {
        _previousStyle = GlobSettings.UsingStyle;
        _previousLook = GlobSettings.ControlsLook;
    }

    [TestCleanup]
    public void Restore()
    {
        GlobSettings.UsingStyle = _previousStyle;
        GlobSettings.ControlsLook = _previousLook;
    }

    [TestMethod]
    [DataRow(ControlsLook.Windows10)]
    [DataRow(ControlsLook.Windows11)]
    public void SvetlaSchema_HlavickyAPlochaAkoWindows(ControlsLook look)
    {
        GlobSettings.ControlsLook = look;
        using var form = new Form();
        using var grid = new DataGridView();
        form.Controls.Add(grid);

        // po tmavej ako pri prepnuti schemy za behu
        Apply(form, Schemes[StyleNames.Dark]);
        Apply(form, Schemes[StyleNames.Light]);

        var box = Schemes[StyleNames.Light].ControlsColorScheme.Box;
        foreach (var header in new[] { grid.ColumnHeadersDefaultCellStyle, grid.RowHeadersDefaultCellStyle })
        {
            Assert.AreEqual(box.BackColor, header.BackColor);
            Assert.AreEqual(box.ForeColor, header.ForeColor);
            // vybrany stlpec: svetly nadych zvyraznenia s textom hlavicky (Windows BCDCF4 s ciernym textom)
            Assert.AreEqual(header.ForeColor, header.SelectionForeColor);
            Assert.AreNotEqual(header.BackColor.ToArgb(), header.SelectionBackColor.ToArgb());
            Assert.IsGreaterThan(0.8f, header.SelectionBackColor.GetBrightness());
        }

        Assert.AreEqual(SystemColors.AppWorkspace, grid.BackgroundColor);
    }

    [TestMethod]
    public void TmavaSchema_HlavickyAPlochaZoSchemy()
    {
        GlobSettings.ControlsLook = ControlsLook.Windows11;
        using var form = new Form();
        using var grid = new DataGridView();
        form.Controls.Add(grid);

        Apply(form, Schemes[StyleNames.Dark]);

        var scheme = Schemes[StyleNames.Dark].ControlsColorScheme;
        Assert.AreEqual(scheme.Button.BackColor, grid.ColumnHeadersDefaultCellStyle.BackColor);
        Assert.AreEqual(scheme.Button.ForeColor, grid.ColumnHeadersDefaultCellStyle.SelectionForeColor);
        Assert.AreEqual(scheme.Box.BackColor, grid.BackgroundColor);
    }

    private static void Apply(Form form, Style style)
    {
        GlobSettings.UsingStyle = style;
        form.ApplyTheme();
    }
}
