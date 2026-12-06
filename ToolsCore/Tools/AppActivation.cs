namespace ToolsCore.Tools;

/// <summary>
/// Navrat do programu z ineho programu (sprava <c>WM_ACTIVATEAPP</c> hlavneho okna). Na rozdiel od
/// <see cref="Form.Activated" /> nepride po zatvoreni vlastneho dialogu - len ked pouzivatel mohol medzitym menit subory
/// v inom programe.
/// </summary>
public static class AppActivation
{
    private const int WmActivateApp = 0x001C;

    /// <summary>
    /// Sprava <paramref name="message" /> z <c>WndProc</c> hlavneho okna oznamuje, ze program sa znova stal aktivnym.
    /// </summary>
    public static bool IsReturn(in Message message) => message.Msg == WmActivateApp && message.WParam != 0;
}
