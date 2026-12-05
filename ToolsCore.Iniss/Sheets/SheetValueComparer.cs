using System.Globalization;

namespace ToolsCore.Iniss.Sheets;

/// <summary>
/// Porovnanie hodnot stlpca podla druhu: cisla v texte ako cisla (vlak <c>611</c> pred <c>3101</c>), cas vratane dni cez
/// polnoc (<c>23:50</c> pred <c>00:10 +1</c>), datum podla datumu. Prazdne hodnoty su vzdy na konci.
/// </summary>
public sealed class SheetValueComparer : IComparer<string>
{
    private readonly SheetValueKind _kind;

    /// <summary>
    /// Vytvori porovnanie pre druh hodnot stlpca.
    /// </summary>
    public SheetValueComparer(SheetValueKind kind) => _kind = kind;

    /// <inheritdoc />
    public int Compare(string? x, string? y)
    {
        x ??= "";
        y ??= "";
        if (x.Length == 0 || y.Length == 0)
            return (x.Length == 0).CompareTo(y.Length == 0);

        return _kind switch
        {
            SheetValueKind.Time when TryMinutes(x, out var a) && TryMinutes(y, out var b) => a.CompareTo(b),
            SheetValueKind.Date when TryDate(x, out var a) && TryDate(y, out var b) => a.CompareTo(b),
            _ => Natural(x, y)
        };
    }

    /// <summary>
    /// Minuty od zaciatku dna z casu <c>HH:mm</c> s pripadnym <c>+N</c> (dni po polnoci) alebo <c>-N</c>.
    /// </summary>
    internal static bool TryMinutes(string text, out int minutes)
    {
        minutes = 0;
        var parts = text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length is 0 or > 2
            || !TimeOnly.TryParseExact(parts[0], ["HH:mm", "H:mm"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
            return false;

        var days = 0;
        if (parts.Length == 2 && !int.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out days))
            return false;

        minutes = days * 1440 + time.Hour * 60 + time.Minute;
        return true;
    }

    private static bool TryDate(string text, out DateOnly date) =>
        DateOnly.TryParseExact(text.Trim(), ["dd.MM.yyyy", "d.M.yyyy"], CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    /// <summary>
    /// Text po castiach: postupnosti cislic sa porovnavaju ako cisla, ostatne podla kultury rozhrania bez velkosti pismen.
    /// </summary>
    internal static int Natural(string x, string y)
    {
        int i = 0, j = 0;
        while (i < x.Length && j < y.Length)
        {
            if (char.IsAsciiDigit(x[i]) && char.IsAsciiDigit(y[j]))
            {
                var si = i;
                var sj = j;
                while (i < x.Length && char.IsAsciiDigit(x[i])) i++;
                while (j < y.Length && char.IsAsciiDigit(y[j])) j++;
                var a = x[si..i].TrimStart('0');
                var b = y[sj..j].TrimStart('0');
                var result = a.Length != b.Length ? a.Length.CompareTo(b.Length) : string.CompareOrdinal(a, b);
                if (result != 0)
                    return result;
            }
            else
            {
                var si = i;
                var sj = j;
                while (i < x.Length && !char.IsAsciiDigit(x[i])) i++;
                while (j < y.Length && !char.IsAsciiDigit(y[j])) j++;
                // abecedne poradie pre pouzivatela (slovenske/ceske pismena), nie poradie kodov znakov
                var result = CultureInfo.CurrentCulture.CompareInfo.Compare(x, si, i - si, y, sj, j - sj, CompareOptions.IgnoreCase);
                if (result != 0)
                    return result;
            }
        }

        return (x.Length - i).CompareTo(y.Length - j);
    }
}
