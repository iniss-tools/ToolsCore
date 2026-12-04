namespace ToolsCore.XML;

/// <summary>
/// Vzhlad ovladacich prvkov (volba na stranke Vzhlad): kto prvky kresli a v akom tvare. Ulozi sa v subore schem.
/// </summary>
public enum ControlsLook
{
    /// <summary>Vo svetlej scheme kresli prvky Windows, v tmavej maju vzhlad beziacej verzie Windows vo farbach schemy.</summary>
    System,

    /// <summary>Vzhlad beziacej verzie Windows vo farbach schemy aj vo svetlej scheme.</summary>
    Windows,

    /// <summary>Vzhlad Windows 10 vo farbach schemy.</summary>
    Windows10,

    /// <summary>Vzhlad Windows 11 vo farbach schemy.</summary>
    Windows11
}
