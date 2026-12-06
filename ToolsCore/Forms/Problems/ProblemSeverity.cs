namespace ToolsCore.Forms.Problems;

/// <summary>
/// Zavaznost problemu v paneli Problemy; poradie je poradie v zozname (chyby prve).
/// </summary>
public enum ProblemSeverity
{
    /// <summary>
    /// Chyba - program alebo INISS s udajmi nebude fungovat spravne.
    /// </summary>
    Error,

    /// <summary>
    /// Upozornenie - udaje funguju, ale nieco sa nepouzije alebo sa sprava inak, nez sa caka.
    /// </summary>
    Warning,

    /// <summary>
    /// Informacia pre pouzivatela.
    /// </summary>
    Info
}
