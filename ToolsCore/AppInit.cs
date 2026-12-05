using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml;
using ExControls;
using ToolsCore.Icons;
using ToolsCore.Iniss.Tools;
using ToolsCore.Tools;
using ToolsCore.XML;
using Serilog;
using Vanara.PInvoke;
using Application = System.Windows.Forms.Application;
using Style = ToolsCore.XML.Style;

namespace ToolsCore;

public static class AppInit
{
    // mutex musi zit cely beh programu - inak ho druha instancia hned ziska a duplicitu nezisti
    private static Mutex? _instanceMutex;

    /// <summary>
    /// Kluc instancie podla spusteneho programu (nie ToolsCore) - kazdy nastroj ma vlastny.
    /// </summary>
    private static string InstanceKey
    {
        get
        {
            var entry = Assembly.GetEntryAssembly();
            var guid = entry?.GetCustomAttribute<GuidAttribute>()?.Value;
            return guid ?? entry?.GetName().Name ?? Application.ProductName ?? "ToolsCore";
        }
    }

    /// <summary>
    /// Pripravi program na spustenie: log, konfiguraciu a styly (poskodene nahradi predvolenymi), jazyk, vzhlad
    /// MessageBoxov a kontrolu duplicitnej instancie.
    /// </summary>
    /// <returns>nastavenia programu platne po cely jeho beh</returns>
    public static AppSession<TC, TS> Initialization<TC, TS>()
        where TC : ConfigBase, new() where TS : Style, new()
    {
        // vedomie o DPI pred akymkolvek oknom (aj hlasenim o poskodenej konfiguracii); predtym dpiAware v app.manifest
        Application.SetHighDpiMode(HighDpiMode.SystemAware);

        // dialogy so spravou s ikonami z banky (chyba, varovanie, informacia, otazka) namiesto systemovych
        ExMessageBox.IconProvider = IconImages.ForMessage;

        // zaznamy pred konfiguraciou, aby uz aj chyba pri nacitani konfiguracie mala kam zapisat
        AppLog.Start();

        //Nastavenie cesty, kde sa maju ukladat konfiguracne subory
        var configsDir = AppPaths.ConfigDir;
        if (!Directory.Exists(configsDir))
            Directory.CreateDirectory(configsDir);

        // import alebo obnova nastaveni pripravena v okne nastaveni (beziaci program by ich prepisal)
        try
        {
            SettingsTransfer.ApplyPending(configsDir);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Log.Error(e, "Pripravene nastavenia sa nepodarilo pouzit");
        }

        // poskodeny konfiguracny subor sa odlozi a program zacne s predvolenym - inak by sa vobec nespustil
        var resetFiles = new List<string>();

        //nacitanie konfiguracneho suboru CONFIG.XML
        var config = ReadOrReset(PathUtils.CombinePath(configsDir, FileConsts.FileConfig)!, XmlSerialization.ReadData<TC>, resetFiles);
        GlobSettings.Fonts = config.Fonts;

        // Predvolene pismo aplikacie = pismo formularov z konfiguracie. Formulare (AutoScaleDimensions podla pisma
        // z navrhu) sa tak preskaluju uz pri vytvoreni a SetFormFont potom pismo nemeni.
        // Musi sa volat pred vytvorenim prveho okna.
        Application.SetDefaultFont(config.Fonts.Controls);

        //nacitanie suboru so stylmi STYLES.XML
        var styles = ReadOrReset(PathUtils.CombinePath(configsDir, FileConsts.FileStyles)!, Styles<TS>.ReadData, resetFiles);
        var usingStyle = (TS)styles.Current(SystemTheme.IsDark);
        GlobSettings.ControlsLook = styles.ControlsLook;
        GlobSettings.UsingStyle = usingStyle;

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        //Nastavenie CultureInfo podla konfiguracie
        var culture = SetLanguage(config);

        //Nastavenie textov tlacitok na MessageBoxoch podla lokalizacie
        ExMessageBox.ButtonOKText = GlobalResources.Global_OK;
        ExMessageBox.ButtonCancelText = GlobalResources.Global_Cancel;
        ExMessageBox.ButtonRetryText = GlobalResources.Global_Retry;
        ExMessageBox.ButtonIgnoreText = GlobalResources.Global_Ignore;
        ExMessageBox.ButtonAbortText = GlobalResources.Global_Abort;
        ExMessageBox.ButtonYesText = GlobalResources.Global_Yes;
        ExMessageBox.ButtonNoText = GlobalResources.Global_No;

        //Nastavenie vizualu MessageBoxov
        MsgBoxStyleInit(usingStyle, config);

        //Zistenie duplicitnej instancie programu - ak je v konfiguracii zakazana, program sa ukonci
        //(az po nastaveni jazyka a MessageBoxov, aby sa dala zobrazit sprava)
        _instanceMutex = new Mutex(false, "Global\\" + InstanceKey);
        bool owned;
        try
        {
            owned = _instanceMutex.WaitOne(0, false);
        }
        catch (AbandonedMutexException)
        {
            // predchadzajuca instancia spadla bez uvolnenia - mutex teraz patri tejto
            owned = true;
        }

        if (!owned && !config.MoreInstance)
        {
            Log.Information("Program uz bezi - druha instancia sa ukoncuje");
            Utils.ShowInfo(string.Format(CultureInfo.CurrentCulture, GlobalResources.Global_AppAlreadyRunning, Application.ProductName));
            AppLog.Stop();
            Environment.Exit(0);
        }

        //Konfiguracia ukoncena
        Log.Information("Program {App} {Version} spusteny: {Path} (Windows {Os}, .NET {Runtime}, jazyk {Culture})", AppPaths.AppName, Application.ProductVersion,
            Application.ExecutablePath, Environment.OSVersion.Version, Environment.Version, culture.Name);

        // oznamenie az v Run - okno vytvorene teraz by uz nedovolilo nastavit sposob spracovania vynimiek
        _resetFiles = resetFiles;
        return new AppSession<TC, TS>(config, styles, usingStyle);
    }

    /// <summary>
    /// Pripravi beh programu bez okna (konzola): log a jazyk podla konfiguracie. Konfiguraciu len cita - chybajucu ani
    /// poskodenu nezapisuje (moze ju mat otvorenu okno programu), pouzije predvolenu. Bez stylov, okien a kontroly instancie.
    /// </summary>
    /// <returns>nastavenia programu</returns>
    public static TC ConsoleInitialization<TC>() where TC : ConfigBase, new()
    {
        AppLog.Start();

        var file = PathUtils.CombinePath(AppPaths.ConfigDir, FileConsts.FileConfig)!;
        TC config;
        try
        {
            config = File.Exists(file) ? XmlSerialization.ReadData<TC>(file) : new TC();
        }
        catch (Exception e) when (e is InvalidOperationException or XmlException or ArgumentException or FormatException or IOException
                                      or UnauthorizedAccessException)
        {
            Log.Warning(e, "Subor {File} sa nepodarilo precitat - pouziju sa predvolene nastavenia", file);
            config = new TC();
        }

        var culture = SetLanguage(config);
        Log.Information("Program {App} {Version} spusteny bez okna: {Path} (Windows {Os}, .NET {Runtime}, jazyk {Culture})", AppPaths.AppName,
            Application.ProductVersion, Environment.ProcessPath, Environment.OSVersion.Version, Environment.Version, culture.Name);
        return config;
    }

    /// <summary>
    /// Jazyk a kultura programu podla konfiguracie - pre vsetky vlakna.
    /// </summary>
    private static CultureInfo SetLanguage(ConfigBase config)
    {
        var culture = CultureInfo.CreateSpecificCulture(config.Language == AppLanguage.Czech ? "cs" : "sk");
        Thread.CurrentThread.CurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        return culture;
    }

    // subory, ktore boli pri spusteni poskodene a nahradili sa predvolenymi
    private static List<string> _resetFiles = [];

    /// <summary>
    /// Spusti hlavne okno programu. Neosetrene vynimky (aj z obsluh udalosti a inych vlakien) zaloguje a zobrazi;
    /// pri ladeni s <see cref="ErrorReport.DebugVariable" /> program spadne. Volat po <see cref="Initialization{TC,TS}" />.
    /// </summary>
    /// <param name="createMainForm">vytvori hlavne okno - az po nastaveni spracovania vynimiek</param>
    public static void Run(Func<Form> createMainForm)
    {
        var crash = !ErrorReport.CatchErrors;

        // musi byt pred vytvorenim prveho okna
        Application.SetUnhandledExceptionMode(crash ? UnhandledExceptionMode.ThrowException : UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ReportException(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            // vlakno mimo UI - program sa aj tak ukonci, aspon nech je zaznam
            Log.Fatal(e.ExceptionObject as Exception, "Neosetrena chyba mimo vlakna okien - program sa ukonci");
            AppLog.Stop();
        };
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Log.Error(e.Exception, "Neosetrena chyba ulohy na pozadi");
            e.SetObserved();
        };

        if (_resetFiles.Count > 0)
            Utils.ShowWarning(string.Format(CultureInfo.CurrentCulture, GlobalResources.Global_ConfigReset, string.Join(", ", _resetFiles)));

        if (crash)
        {
            Application.Run(WithTaskbarIcon(createMainForm()));
        }
        else
        {
            try
            {
                Application.Run(WithTaskbarIcon(createMainForm()));
            }
            catch (Exception exception)
            {
                // napr. chyba v konstruktore hlavneho okna - nie je v slucke sprav, ThreadException ju nezachyti
                ReportException(exception);
            }
        }

        Log.Information("Program sa ukoncuje");
        AppLog.Stop();
    }

    // ikony triedy hlavneho okna - trieda ich pouziva, kym program bezi
    private static (Icon Big, Icon Small)? _classIcons;

    /// <summary>
    /// Ikona hlavneho okna aj ako ikona jeho triedy okna. Panel uloh si ikonu okna vypyta hned po jeho zobrazeni;
    /// ak vlakno okna prave pracuje (nacitanie pri starte), neodpovie vcas a panel vezme ikonu triedy. Tu WinForms
    /// nenastavuje, takze by panel ukazal vseobecnu ikonu Windows, kym sa okno nezmeni (napr. titulok).
    /// </summary>
    private static Form WithTaskbarIcon(Form form)
    {
        void Apply()
        {
            if (form.Icon is not { } icon)
                return;
            _classIcons ??= (new Icon(icon, SystemInformation.IconSize), new Icon(icon, SystemInformation.SmallIconSize));
            User32.SetClassLong(form.Handle, User32.GetClassLongFlag.GCLP_HICON, _classIcons.Value.Big.Handle);
            User32.SetClassLong(form.Handle, User32.GetClassLongFlag.GCLP_HICONSM, _classIcons.Value.Small.Handle);
        }

        if (form.IsHandleCreated)
            Apply();
        form.HandleCreated += (_, _) => Apply();
        return form;
    }

    private static void ReportException(Exception exception)
    {
        try
        {
            ErrorReport.Show(exception);
        }
        catch (Exception displayError)
        {
            // chyba v samotnom okne chyby by sa inak zacyklila cez ThreadException
            Log.Error(displayError, "Okno chyby sa nepodarilo zobrazit (povodna chyba: {Error})", exception.Message);
        }
    }

    /// <summary>
    /// Nacita konfiguracny subor. Ak je poskodeny, odlozi ho vedla ako <c>.bad</c> a nacita predvoleny.
    /// </summary>
    private static T ReadOrReset<T>(string fileName, Func<string, T> read, List<string> resetFiles)
    {
        try
        {
            return read(fileName);
        }
        catch (Exception e) when (e is InvalidOperationException or XmlException or ArgumentException or FormatException)
        {
            var bad = fileName + ".bad";
            Log.Warning(e, "Subor {File} je poskodeny - odlozeny ako {Bad}, pouziju sa predvolene nastavenia", fileName, bad);
            File.Move(fileName, bad, true);
            resetFiles.Add(Path.GetFileName(fileName));
            return read(fileName);
        }
    }

    public static void MsgBoxStyleInit(Style usingStyle, ConfigBase config)
    {
        //Nastavenie vizualu MessageBoxov
        ExMessageBox.Style = new ExMessageBoxStyle
        {
            UseDarkTitleBar = usingStyle.DarkTitleBar,
            ForeColor = usingStyle.ControlsColorScheme.Box.ForeColor,
            BackColor = usingStyle.ControlsColorScheme.Box.BackColor,
            FooterBackColor = usingStyle.ControlsColorScheme.Panel.BackColor,
            Look = usingStyle.Look,
            ButtonBackColor = usingStyle.ControlsColorScheme.Button.BackColor,
            ButtonBorderColor = usingStyle.ControlsColorScheme.Border.ForeColor,
            ButtonForeColor = usingStyle.ControlsColorScheme.Button.ForeColor,
            AccentColor = usingStyle.ControlsColorScheme.Accent.BackColor,
            ButtonsFont = config.Fonts.Controls
        };
    }
}