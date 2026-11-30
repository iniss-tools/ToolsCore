using Microsoft.Win32;
using Serilog;
using ToolsCore.XML;

namespace ToolsCore.Tools;

/// <summary>
/// Svetly alebo tmavy rezim aplikacii vo Windows (Nastavenia - Prisposobenie - Farby).
/// </summary>
public static class SystemTheme
{
    private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    /// <summary>
    /// Windows je v tmavom rezime aplikacii.
    /// </summary>
    public static bool IsDark
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKey);
            return key?.GetValue("AppsUseLightTheme") is int value && value == 0;
        }
    }

    /// <summary>
    /// Kym je hlavne okno otvorene, sleduje zmenu rezimu Windows (aj automaticku vecer) a pri volbe Podla svetleho alebo
    /// tmaveho rezimu Windows prepne schemu vo vsetkych otvorenych oknach ako po ulozeni nastaveni. Volat vo vlakne okien
    /// (konstruktor alebo Load hlavneho okna).
    /// </summary>
    /// <param name="session">nastavenia programu so schemami</param>
    /// <param name="mainForm">hlavne okno - sledovanie skonci jeho zrusenim</param>
    /// <param name="refreshMain">prekresli hlavne okno po zmene schemy (ako po ulozeni nastaveni)</param>
    public static void Follow<TConfig, TStyle>(AppSession<TConfig, TStyle> session, Form mainForm, Action refreshMain)
        where TConfig : ConfigBase where TStyle : Style, new()
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(mainForm);
        ArgumentNullException.ThrowIfNull(refreshMain);

        // spravy o zmene prichadzaju z vlakna SystemEvents - schema sa meni vo vlakne okien
        var context = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
        var dark = IsDark;

        void Check()
        {
            var now = IsDark;
            // Windows posiela pri prepnuti viac sprav za sebou - plati len prva so zmenou
            if (now == dark || mainForm.IsDisposed)
                return;

            dark = now;
            if (!session.FollowSystem(now))
                return;

            Log.Information("Windows prepol na {Mode} rezim - schema {Scheme}", now ? "tmavy" : "svetly", session.UsingStyle.Name);
            FormUtils.RefreshTheme(mainForm);
            AppInit.MsgBoxStyleInit(session.UsingStyle, session.Config);
            refreshMain();
        }

        // zmenu rezimu hlasi WM_SETTINGCHANGE "ImmersiveColorSet" (kategoria General); stav sa porovna s registrom
        void OnPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e) => context.Post(_ => Check(), null);

        SystemEvents.UserPreferenceChanged += OnPreferenceChanged;
        mainForm.Disposed += (_, _) => SystemEvents.UserPreferenceChanged -= OnPreferenceChanged;
    }
}
