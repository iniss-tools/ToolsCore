using ToolsCore.XML;

namespace ToolsCore;

/// <summary>
/// Nastavenia programu, ktore platia po cely jeho beh: konfiguracia, zoznam stylov a prave pouzivany styl.
/// </summary>
/// <remarks>Vytvara ju <see cref="AppInit.Initialization{TC,TS}" /> pri starte programu.</remarks>
/// <typeparam name="TConfig">Konfiguracia programu (config.xml).</typeparam>
/// <typeparam name="TStyle">Styl programu (styles.xml).</typeparam>
public sealed class AppSession<TConfig, TStyle>(TConfig config, Styles<TStyle> styles, TStyle usingStyle)
    where TConfig : ConfigBase where TStyle : Style, new()
{
    /// <summary>
    /// Konfiguracia programu.
    /// </summary>
    public TConfig Config { get; set; } = config;

    /// <summary>
    /// Vsetky styly programu.
    /// </summary>
    public Styles<TStyle> Styles { get; set; } = styles;

    /// <summary>
    /// Prave pouzivany styl. Nastavi aj <see cref="GlobSettings.UsingStyle" />, podla ktoreho sa stylizuju
    /// okna a prvky z kniznic.
    /// </summary>
    public TStyle UsingStyle
    {
        get;
        set
        {
            field = value;
            GlobSettings.UsingStyle = value;
        }
    } = usingStyle;

    /// <summary>
    /// Schema podla rezimu Windows, ak sa nim program riadi (volba na stranke Vzhlad): nastavi ju ako pouzivanu.
    /// Plati ulozena volba - neulozene zmeny v otvorenom okne nastaveni sa prejavia az po ich ulozeni.
    /// </summary>
    /// <param name="windowsDark">Windows je v tmavom rezime</param>
    /// <returns><see langword="true" />, ak sa pouzivana schema zmenila</returns>
    public bool FollowSystem(bool windowsDark)
    {
        if (!Styles.FollowSystem)
            return false;

        var style = (TStyle)Styles.Current(windowsDark);
        if (ReferenceEquals(style, UsingStyle))
            return false;

        UsingStyle = style;
        return true;
    }
}
