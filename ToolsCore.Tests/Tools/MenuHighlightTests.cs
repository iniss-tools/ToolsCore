using ExControls;
using ToolsCore.Tools;
using ToolsCore.XML;

namespace ToolsCore.Tests.Tools;

/// <summary>
/// Polozka ponuky a panela nastrojov pod mysou vo vzhlade Windows 10 a 11 ako v systemovom vzhlade: nadych farby
/// zvyraznenia na farbe boxu s ramom farbou zvyraznenia (Windows B3D7F3 s ramom 0078D7), text polozky ostava - aj vo
/// svetlej scheme po prepnuti z tmavej.
/// </summary>
[STATestClass]
public class MenuHighlightTests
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
    public void Zvyraznenie_TmavaPotomSvetla_SvetlyNadychSRamomATextPolozky(ControlsLook look)
    {
        GlobSettings.ControlsLook = look;
        using var form = new Form();
        using var menu = new MenuStrip();
        var selected = new ToolStripMenuItem("Subor");
        var other = new ToolStripMenuItem("Upravy");
        menu.Items.AddRange(selected, other);
        form.Controls.Add(menu);

        Apply(form, Schemes[StyleNames.Dark]);
        Apply(form, Schemes[StyleNames.Light]);
        selected.Select();

        var scheme = Schemes[StyleNames.Light].ControlsColorScheme;
        Assert.AreEqual(scheme.Panel.ForeColor, selected.ForeColor);
        Assert.AreEqual(selected.ForeColor, DrawnTextColor(menu.Renderer, selected));
        Assert.AreEqual(other.ForeColor, DrawnTextColor(menu.Renderer, other));

        // rovnake farby ako systemovy vzhlad (pri predvolenych farbach Windows B3D7F3 a stlacene 80BCEB)
        var table = ((ToolStripProfessionalRenderer)menu.Renderer).ColorTable;
        var system = new ProfessionalColorTable();
        Assert.AreEqual(system.ButtonSelectedGradientBegin.ToArgb(), table.MenuItemSelected.ToArgb());
        Assert.AreEqual(system.ButtonSelectedGradientBegin.ToArgb(), table.ButtonSelectedGradientBegin.ToArgb());
        Assert.AreEqual(system.ButtonPressedGradientBegin.ToArgb(), table.ButtonPressedGradientBegin.ToArgb());
        Assert.AreEqual(scheme.Highlight.BackColor, table.MenuItemBorder);
        Assert.AreEqual(scheme.Highlight.BackColor, table.ButtonSelectedBorder);
        // polozka s otvorenou ponukou ma farbu ponuky
        Assert.AreEqual(table.ToolStripDropDownBackground, table.MenuItemPressedGradientBegin);
    }

    [TestMethod]
    public void Zvyraznenie_TmavaSchema_TmavyNadychSRamom()
    {
        GlobSettings.ControlsLook = ControlsLook.Windows11;
        using var form = new Form();
        using var tools = new ToolStrip();
        form.Controls.Add(tools);

        Apply(form, Schemes[StyleNames.Dark]);

        var scheme = Schemes[StyleNames.Dark].ControlsColorScheme;
        var table = ((ToolStripProfessionalRenderer)tools.Renderer).ColorTable;
        // svetly text tmavej schemy ostava citatelny, ram je farba zvyraznenia
        Assert.IsLessThan(0.3f, table.ButtonSelectedGradientBegin.GetBrightness());
        Assert.AreNotEqual(scheme.Box.BackColor.ToArgb(), table.ButtonSelectedGradientBegin.ToArgb());
        Assert.AreEqual(scheme.Highlight.BackColor, table.ButtonSelectedBorder);
        Assert.AreEqual(table.ButtonSelectedGradientBegin, table.ButtonCheckedHighlight);
    }

    [TestMethod]
    public void DrawItemText_SystemovyVzhlad_TextPolozkyBezZmeny()
    {
        GlobSettings.ControlsLook = ControlsLook.System;
        using var form = new Form();
        using var menu = new MenuStrip();
        var selected = new ToolStripMenuItem("Subor");
        menu.Items.Add(selected);
        form.Controls.Add(menu);

        Apply(form, Schemes[StyleNames.Light]);
        selected.Select();

        Assert.AreEqual(selected.ForeColor, DrawnTextColor(menu.Renderer, selected));
    }

    [TestMethod]
    public void Ponuka_Windows11_RozbalenaPonukaVoFarbeBoxu()
    {
        GlobSettings.ControlsLook = ControlsLook.Windows11;
        using var form = new Form();
        using var menu = new MenuStrip();
        var top = new ToolStripMenuItem("Subor");
        var child = new ToolStripMenuItem("Otvorit");
        top.DropDownItems.Add(child);
        menu.Items.Add(top);
        form.Controls.Add(menu);
        using var context = new ContextMenuStrip();
        var contextItem = new ToolStripMenuItem("Kopirovat");
        context.Items.Add(contextItem);

        Apply(form, Schemes[StyleNames.Light]);
        FormUtils.ChangeColorContextMenu(Schemes[StyleNames.Light], context);

        // rozbalena ponuka je zoznam - biela ako vo Windows, polozky panela nastrojov a menu farby panela
        var scheme = Schemes[StyleNames.Light].ControlsColorScheme;
        Assert.AreEqual(scheme.Panel.BackColor, top.BackColor);
        Assert.AreEqual(scheme.Box.BackColor, child.BackColor);
        Assert.AreEqual(scheme.Box.BackColor, contextItem.BackColor);
        var table = ((ToolStripProfessionalRenderer)menu.Renderer).ColorTable;
        Assert.AreEqual(scheme.Box.BackColor, table.ToolStripDropDownBackground);
        Assert.AreEqual(scheme.Box.BackColor, table.ImageMarginGradientBegin);
    }

    [TestMethod]
    public void ZnackaZaskrtnutia_Windows11_PodkladSRamomAkoSystem()
    {
        GlobSettings.ControlsLook = ControlsLook.Windows11;
        using var form = new Form();
        using var menu = new MenuStrip();
        var top = new ToolStripMenuItem("Upravy");
        var item = new ToolStripMenuItem("Zalamovat") { Checked = true };
        top.DropDownItems.Add(item);
        menu.Items.Add(top);
        form.Controls.Add(menu);
        Apply(form, Schemes[StyleNames.Light]);

        var table = ((ToolStripProfessionalRenderer)menu.Renderer).ColorTable;
        using var bitmap = new Bitmap(40, item.Height);
        using (var g = Graphics.FromImage(bitmap))
        using (var check = new Bitmap(16, 16))
        {
            g.Clear(Color.Magenta);
            menu.Renderer.DrawItemCheck(new ToolStripItemImageRenderEventArgs(g, item, check, new Rectangle(4, (item.Height - 16) / 2, 16, 16)));
        }

        // system: B5D7F3 s ramom 0078D7 okolo znacky
        var system = new ProfessionalColorTable();
        Assert.AreEqual(system.ButtonSelectedGradientBegin.ToArgb(), table.CheckBackground.ToArgb());
        Assert.AreEqual(table.CheckBackground.ToArgb(), bitmap.GetPixel(4, item.Height / 2).ToArgb());
        Assert.AreEqual(table.ButtonSelectedBorder.ToArgb(), bitmap.GetPixel(2, item.Height / 2).ToArgb());
        Assert.AreEqual(Color.Magenta.ToArgb(), bitmap.GetPixel(30, item.Height / 2).ToArgb());
    }

    private static void Apply(Form form, Style style)
    {
        GlobSettings.UsingStyle = style;
        form.ApplyTheme();
    }

    private static Color DrawnTextColor(ToolStripRenderer renderer, ToolStripItem item)
    {
        using var bitmap = new Bitmap(100, 24);
        using var g = Graphics.FromImage(bitmap);
        var args = new ToolStripItemTextRenderEventArgs(g, item, item.Text, new Rectangle(0, 0, 100, 24), item.ForeColor,
            item.Font, TextFormatFlags.Default);
        renderer.DrawItemText(args);
        return args.TextColor;
    }
}
