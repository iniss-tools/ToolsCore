using System.ComponentModel;
using System.Windows.Forms.Design;
using ExControls;

namespace ToolsCore.Forms;

/// <summary>
/// Pole na hladanie v paneli nastrojov: <see cref="ExTextBox" /> s napovedou (tema ako ostatne polia), Escape ho vyprazdni.
/// Zmenu textu hlasi <see cref="ToolStripItem.TextChanged" />.
/// </summary>
[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip)]
public class ToolStripSearchBox : ToolStripControlHost
{
    /// <summary>
    /// Nove pole.
    /// </summary>
    public ToolStripSearchBox() : base(new ExTextBox { BorderStyle = BorderStyle.FixedSingle })
    {
        TextBox.KeyDown += TextBox_KeyDown;
    }

    /// <summary>
    /// Vlozene pole.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ExTextBox TextBox => (ExTextBox)Control;

    /// <summary>
    /// Napoveda v prazdnom poli.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? HintText
    {
        get => TextBox.HintText;
        set => TextBox.HintText = value;
    }

    private void TextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Escape || TextBox.TextLength == 0)
            return;
        TextBox.Clear();
        e.Handled = true;
        e.SuppressKeyPress = true;
    }
}
