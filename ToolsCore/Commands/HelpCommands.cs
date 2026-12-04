using ToolsCore.Properties;

namespace ToolsCore.Commands;

/// <summary>
/// Spolocne prikazy ponuky Pomocnik vsetkych programov. Text v jazyku programu potrebuje strom klavesovych skratiek,
/// ked nedostane polozky ponuky (okno nastaveni bez hlavneho okna), hladanie prikazu a hlasenie konfliktu skratiek.
/// Identifikator je nazov prvku skratky v config.xml - nesmie sa menit.
/// </summary>
public static class HelpCommands
{
    /// <summary>
    /// Okno O programe.
    /// </summary>
    public static CommandInfo InfoApp => new("InfoApp", Resources.Cmd_InfoApp, Keys.None);

    /// <summary>
    /// Kontrola novej verzie programu.
    /// </summary>
    public static CommandInfo CheckUpdates => new("CheckUpdates", Resources.Cmd_CheckUpdates, Keys.None);

    /// <summary>
    /// Otvorenie priecinka s logmi.
    /// </summary>
    public static CommandInfo ShowLogs => new("ShowLogs", Resources.Cmd_ShowLogs, Keys.None);

    /// <summary>
    /// Nahlasenie chyby na GitHub Issues.
    /// </summary>
    public static CommandInfo ReportBug => new("ReportBug", Resources.Cmd_ReportBug, Keys.None);

    /// <summary>
    /// Navrh novej funkcie na GitHub Issues.
    /// </summary>
    public static CommandInfo SuggestFeature => new("SuggestFeature", Resources.Cmd_SuggestFeature, Keys.None);

    /// <summary>
    /// Vsetky spolocne prikazy ponuky Pomocnik v poradi ponuky.
    /// </summary>
    public static IReadOnlyList<CommandInfo> All => [InfoApp, CheckUpdates, ShowLogs, ReportBug, SuggestFeature];
}
