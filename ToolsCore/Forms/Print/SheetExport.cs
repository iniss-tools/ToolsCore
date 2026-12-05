using System.Globalization;
using Serilog;
using ToolsCore.Iniss.Sheets;
using ToolsCore.Properties;
using ToolsCore.Tools;

namespace ToolsCore.Forms.Print;

/// <summary>
/// Ulozenie tabuliek po vybere suboru: .xlsx (kazda tabulka na vlastny harok) alebo CSV (viac tabuliek v jednej so
/// stlpcom s nazvom casti).
/// </summary>
public static class SheetExport
{
    /// <summary>
    /// Opyta sa na subor a ulozi do neho tabulky; chybu ukaze a zapise do logu.
    /// </summary>
    /// <param name="owner">Okno, ktoremu patri dialog.</param>
    /// <param name="sheets">Tabulky.</param>
    /// <param name="fileName">Navrhnuty nazov suboru bez pripony (nepovolene znaky sa vynechaju).</param>
    /// <returns><see langword="true" />, ak sa subor ulozil.</returns>
    public static async Task<bool> SaveAsync(IWin32Window owner, IReadOnlyList<Sheet> sheets, string fileName)
    {
        ArgumentNullException.ThrowIfNull(sheets);

        using var dialog = new SaveFileDialog();
        dialog.Filter = Resources.Sheet_SaveFilter;
        dialog.FileName = SafeFileName(fileName);
        dialog.DefaultExt = "xlsx";
        dialog.AddExtension = true;
        if (await dialog.ShowDialogAsync(owner) != DialogResult.OK)
            return false;

        var path = dialog.FileName;
        var csv = string.Equals(Path.GetExtension(path), ".csv", StringComparison.OrdinalIgnoreCase);
        try
        {
            if (csv)
                SheetCsv.Save(Merge(sheets), path);
            else
                XlsxWriter.Save(sheets, path);
            Log.Information("Tabulka ulozena do {Path} ({Rows} riadkov)", path, sheets.Sum(sheet => sheet.Rows.Count));
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error(e, "Tabulku sa nepodarilo ulozit do {Path}", path);
            Utils.ShowError(string.Format(CultureInfo.CurrentCulture, Resources.Sheet_SaveFailed, path, e.Message));
            return false;
        }
    }

    /// <summary>
    /// Nazov suboru bez znakov, ktore Windows v nazve nedovoli.
    /// </summary>
    public static string SafeFileName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var invalid = Path.GetInvalidFileNameChars();
        return new string(name.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray()).Trim();
    }

    /// <summary>
    /// Jedna tabulka z casti s rovnakymi stlpcami; pri viacerych castiach prvy stlpec nesie nazov casti.
    /// </summary>
    internal static Sheet Merge(IReadOnlyList<Sheet> sheets)
    {
        if (sheets.Count == 1)
            return sheets[0];
        if (sheets.Count == 0)
            return new Sheet("", [], []);

        var columns = new List<SheetColumn> { new("section", Resources.Sheet_SectionColumn) };
        columns.AddRange(sheets[0].Columns);
        var rows = sheets
            .SelectMany(sheet => sheet.Rows.Select(row => (IReadOnlyList<string>)row.Prepend(sheet.Title).ToList()))
            .ToList();
        return new Sheet(sheets[0].Title, columns, rows);
    }
}
