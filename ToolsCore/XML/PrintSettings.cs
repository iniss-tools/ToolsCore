using System.Xml.Serialization;

namespace ToolsCore.XML;

/// <summary>
/// Zapamatane nastavenie tlace jedneho zoznamu (okno <c>FPrintSheet</c>): stlpce, zoradenie, rozlozenie a orientacia.
/// </summary>
public sealed class PrintSettings
{
    /// <summary>Identifikator zoznamu v programe (napr. <c>Trains</c>).</summary>
    [XmlAttribute("id")]
    public string Id { get; set; } = "";

    /// <summary>Kluce tlacenych stlpcov v poradi.</summary>
    [XmlElement("Column")]
    public List<string> Columns { get; set; } = [];

    /// <summary>Kluc stlpca, podla ktoreho sa zoraduje; prazdny = poradie programu.</summary>
    [XmlAttribute("sort")]
    public string Sort { get; set; } = "";

    /// <summary>Zostupne zoradenie.</summary>
    [XmlAttribute("descending"), DefaultValue(false)]
    public bool Descending { get; set; }

    /// <summary>Poradie zvoleneho rozlozenia (napr. zvlast prichody a odchody).</summary>
    [XmlAttribute("layout"), DefaultValue(0)]
    public int Layout { get; set; }

    /// <summary>Strana na sirku.</summary>
    [XmlAttribute("landscape"), DefaultValue(false)]
    public bool Landscape { get; set; }

    /// <summary>Velkost pisma tabulky v bodoch.</summary>
    [XmlAttribute("fontSize"), DefaultValue(8.5f)]
    public float FontSize { get; set; } = 8.5f;

    /// <summary>Kopia.</summary>
    public PrintSettings Clone() => new()
    {
        Id = Id, Columns = [.. Columns], Sort = Sort, Descending = Descending, Layout = Layout, Landscape = Landscape,
        FontSize = FontSize
    };
}
