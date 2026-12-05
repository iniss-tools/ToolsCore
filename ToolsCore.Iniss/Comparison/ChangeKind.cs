namespace ToolsCore.Iniss.Comparison;

/// <summary>
/// Druh zmeny polozky medzi povodnymi a novymi udajmi.
/// </summary>
public enum ChangeKind
{
    /// <summary>Polozka je len v novych udajoch.</summary>
    Added,

    /// <summary>Polozka je len v povodnych udajoch.</summary>
    Removed,

    /// <summary>Polozka je v oboch, s inymi udajmi.</summary>
    Changed
}
