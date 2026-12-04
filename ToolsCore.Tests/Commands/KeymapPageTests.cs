using System.Globalization;
using System.Reflection;
using ToolsCore.Commands;
using ToolsCore.Forms;
using ToolsCore.XML;

namespace ToolsCore.Tests.Commands;

/// <summary>
/// Strom stranky Klavesove skratky po otvoreni ukazuje zaciatok stromu, nie prvy prikaz posunuty navrch.
/// </summary>
[STATestClass]
public class KeymapPageTests
{
    // okno > ponuka > vela prikazov - strom sa do stranky nezmesti cely
    private static List<KeymapNode> Roots()
    {
        var menu = new KeymapNode("Súbor");
        for (var i = 0; i < 60; i++)
        {
            var id = "Cmd" + i.ToString(CultureInfo.InvariantCulture);
            menu.Children.Add(new KeymapNode(id, new CommandInfo(id, id, Keys.None)));
        }

        var root = new KeymapNode("Hlavné okno");
        root.Children.Add(menu);
        return [root];
    }

    private static TreeView Tree(KeymapPage page) =>
        (TreeView)typeof(KeymapPage).GetField("tvCommands", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(page)!;

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void Strom_NaplnenyNaSkrytejStranke_PoZobrazeniZacinaOknom(bool formShownFirst)
    {
        // okno nastaveni plni stranku pri nacitani, ked je este skryta a ma velkost z navrhu panela; strom moze mat
        // handle (okno uz je zobrazene) aj nemusi
        using var form = new Form
        {
            StartPosition = FormStartPosition.Manual, Location = new Point(-3000, -3000), ClientSize = new Size(640, 480),
            ShowInTaskbar = false, FormBorderStyle = FormBorderStyle.None
        };
        var panel = new Panel { Dock = DockStyle.Fill, Visible = false, Size = new Size(120, 60) };
        var page = new KeymapPage { Dock = DockStyle.Fill };
        panel.Controls.Add(page);
        form.Controls.Add(panel);
        if (formShownFirst)
            form.Show();

        page.LoadCommands(Roots(), new ShortcutMap());
        panel.Visible = true;
        form.Show();
        Application.DoEvents();

        var tree = Tree(page);
        Assert.AreEqual("Cmd0", tree.SelectedNode?.Text);
        Assert.AreSame(tree.Nodes[0], tree.TopNode, "nadpis okna nad prvym prikazom ma byt vidno");
    }

    [TestMethod]
    public void Strom_PrestavbaSVybranymPrikazomDalejVStrome_PrikazJeVidno()
    {
        using var form = new Form
        {
            StartPosition = FormStartPosition.Manual, Location = new Point(-3000, -3000), ClientSize = new Size(640, 480),
            ShowInTaskbar = false, FormBorderStyle = FormBorderStyle.None
        };
        var page = new KeymapPage { Dock = DockStyle.Fill };
        form.Controls.Add(page);
        form.Show();
        page.LoadCommands(Roots(), new ShortcutMap());

        // prestavba stromu po zmene skratky vyberie upraveny prikaz
        typeof(KeymapPage).GetMethod("RebuildTree", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(page, ["Cmd50"]);
        Application.DoEvents();

        var tree = Tree(page);
        Assert.AreEqual("Cmd50", tree.SelectedNode?.Text);
        Assert.IsTrue(tree.SelectedNode!.IsVisible, "vybrany prikaz ma byt vidno");
    }
}
