using ToolsCore.Iniss.Comparison;

namespace ToolsCore.Forms.Compare;

/// <summary>
/// Polozka porovnania, ktoru pouzivatel otvoril (dvojklik alebo Enter).
/// </summary>
/// <param name="item">Polozka s cielom <see cref="CompareItem.Target" />.</param>
public sealed class CompareItemEventArgs(CompareItem item) : EventArgs
{
    /// <summary>Otvorena polozka.</summary>
    public CompareItem Item { get; } = item;
}
