using System.ComponentModel;
using System.Drawing.Printing;
using System.Globalization;
using ToolsCore.Iniss.Sheets;
using ToolsCore.Properties;

namespace ToolsCore.Forms.Print;

/// <summary>
/// Tlac tabuliek <see cref="Sheet" /> - nadpis a podnadpis na kazdej strane, casti s nadpisom, hlavicka tabulky
/// opakovana na kazdej strane, zalomenie textu v bunkach, ked sa stlpce nezmestia na sirku strany, a v pate datum
/// tlace a cislo strany. Rozlozenie sa pocita az pri prvej strane grafikou tlaciarne (aj v nahlade).
/// </summary>
public sealed class SheetPrintDocument : PrintDocument
{
    // odsadenie textu v bunke a medzery medzi blokmi v stotinach palca (jednotka grafiky tlace)
    private const float CellPaddingX = 4;
    private const float CellPaddingY = 2;
    private const float BlockGap = 8;

    private readonly StringFormat _format = new(StringFormat.GenericDefault) { Trimming = StringTrimming.Word };
    private Font _font = new("Segoe UI", 8.5f);
    private Font _bold = new("Segoe UI", 8.5f, FontStyle.Bold);
    private Font _title = new("Segoe UI", 13f, FontStyle.Bold);
    private Font _small = new("Segoe UI", 7.5f);
    private Layout? _layout;
    private int _page;

    /// <summary>Nadpis na kazdej strane.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Title { get; set; } = "";

    /// <summary>Podnadpis pod nadpisom (napr. stanica a obdobie); prazdny sa netlaci.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Subtitle { get; set; } = "";

    /// <summary>
    /// Casti - tabulky s rovnakymi stlpcami; nadpis casti sa tlaci, ked nie je prazdny.
    /// </summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<Sheet> Sections { get; set; } = [];

    /// <summary>Pocet stran poslednej tlace (aj nahladu).</summary>
    public int PageCount => _layout?.Pages.Count ?? 0;

    /// <summary>
    /// Velkost pisma tabulky v bodoch; nadpis a pata sa prisposobia.
    /// </summary>
    public void SetFontSize(float size)
    {
        DisposeFonts();
        _font = new Font("Segoe UI", size);
        _bold = new Font("Segoe UI", size, FontStyle.Bold);
        _title = new Font("Segoe UI", size + 4.5f, FontStyle.Bold);
        _small = new Font("Segoe UI", Math.Max(6f, size - 1f));
    }

    /// <inheritdoc />
    protected override void OnBeginPrint(PrintEventArgs e)
    {
        _layout = null;
        _page = 0;
        base.OnBeginPrint(e);
    }

    /// <inheritdoc />
    protected override void OnPrintPage(PrintPageEventArgs e)
    {
        base.OnPrintPage(e);
        if (e.Graphics is not { } g)
            return;

        _layout ??= Paginate(g, e.MarginBounds);
        if (_page < _layout.Pages.Count)
            DrawPage(g, e.MarginBounds, _layout, _page);
        _page++;
        e.HasMorePages = _page < _layout.Pages.Count;
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DisposeFonts();
            _format.Dispose();
        }

        base.Dispose(disposing);
    }

    private void DisposeFonts()
    {
        _font.Dispose();
        _bold.Dispose();
        _title.Dispose();
        _small.Dispose();
    }

    private IReadOnlyList<SheetColumn> Columns => Sections.Count > 0 ? Sections[0].Columns : [];

    /// <summary>
    /// Bloky stran (druh, cast, riadok) - rozlozenie bez tlaciarne pre testy.
    /// </summary>
    internal IReadOnlyList<IReadOnlyList<(string Kind, int Section, int Row)>> LayoutPages(Graphics g, Rectangle bounds) =>
        Paginate(g, bounds).Pages.Select(page => (IReadOnlyList<(string, int, int)>)page
            .Select(block => (block.Kind.ToString(), block.Section, block.Row)).ToList()).ToList();

    // ---- rozlozenie ----

    private sealed record Layout(float[] Widths, float HeaderHeight, float TopHeight, float FooterHeight, List<List<Block>> Pages);

    private enum BlockKind { SectionTitle, Header, Row, Empty }

    private sealed record Block(BlockKind Kind, int Section, int Row, float Height);

    private Layout Paginate(Graphics g, Rectangle bounds)
    {
        var widths = ColumnWidths(g, bounds.Width);
        var headerHeight = Columns.Select((c, i) => Measure(g, c.Header, _bold, widths[i])).DefaultIfEmpty(0).Max();
        var topHeight = g.MeasureString(Title.Length > 0 ? Title : " ", _title).Height
                        + (Subtitle.Length > 0 ? g.MeasureString(Subtitle, _font).Height : 0) + BlockGap;
        var footerHeight = g.MeasureString(" ", _small).Height + BlockGap;
        var available = bounds.Height - topHeight - footerHeight;

        var pages = new List<List<Block>> { new() };
        var used = 0f;
        var tableOnPage = false;

        void NewPage()
        {
            pages.Add([]);
            used = 0;
            tableOnPage = false;
        }

        void Add(Block block)
        {
            pages[^1].Add(block);
            used += block.Height;
        }

        for (var s = 0; s < Sections.Count; s++)
        {
            var section = Sections[s];
            var titleHeight = section.Title.Length > 0 ? g.MeasureString(section.Title, _bold).Height + BlockGap / 2 : 0;
            var gap = pages[^1].Count > 0 ? BlockGap : 0;
            var firstRow = section.Rows.Count > 0 ? RowHeight(g, section.Rows[0], widths) : Measure(g, Resources.Print_Empty, _font, bounds.Width);

            // nadpis casti nezostane sam na konci strany
            if (pages[^1].Count > 0 && used + gap + titleHeight + headerHeight + firstRow > available)
                NewPage();
            else
                used += gap;

            if (titleHeight > 0)
                Add(new Block(BlockKind.SectionTitle, s, -1, titleHeight));
            Add(new Block(BlockKind.Header, s, -1, headerHeight));
            tableOnPage = true;

            if (section.Rows.Count == 0)
            {
                Add(new Block(BlockKind.Empty, s, -1, firstRow));
                continue;
            }

            for (var r = 0; r < section.Rows.Count; r++)
            {
                var height = r == 0 ? firstRow : RowHeight(g, section.Rows[r], widths);
                if (used + height > available && tableOnPage && pages[^1][^1].Kind == BlockKind.Row)
                {
                    NewPage();
                    Add(new Block(BlockKind.Header, s, -1, headerHeight));
                    tableOnPage = true;
                }

                Add(new Block(BlockKind.Row, s, r, height));
            }
        }

        return new Layout(widths, headerHeight, topHeight, footerHeight, pages);
    }

    /// <summary>
    /// Sirky stlpcov: prirodzene (najsirsia hodnota), ked sa zmestia; inak dostanu uzke stlpce svoju sirku a zvysok sa
    /// rozdeli rovnako medzi siroke, v ktorych sa text zalomi.
    /// </summary>
    private float[] ColumnWidths(Graphics g, float available)
    {
        var columns = Columns;
        var natural = new float[columns.Count];
        for (var c = 0; c < columns.Count; c++)
        {
            var width = g.MeasureString(columns[c].Header, _bold).Width;
            foreach (var section in Sections)
                foreach (var row in section.Rows)
                    width = Math.Max(width, g.MeasureString(row[c], _font).Width);
            natural[c] = width + 2 * CellPaddingX + 1;
        }

        if (natural.Sum() <= available)
            return natural;

        var widths = new float[columns.Count];
        var open = Enumerable.Range(0, columns.Count).ToList();
        var rest = available;
        while (open.Count > 0)
        {
            var share = rest / open.Count;
            var narrow = open.Where(c => natural[c] <= share).ToList();
            if (narrow.Count == 0)
            {
                foreach (var c in open)
                    widths[c] = share;
                break;
            }

            foreach (var c in narrow)
            {
                widths[c] = natural[c];
                rest -= natural[c];
                open.Remove(c);
            }
        }

        return widths;
    }

    private float RowHeight(Graphics g, IReadOnlyList<string> row, float[] widths) =>
        row.Select((value, c) => Measure(g, value, _font, widths[c])).DefaultIfEmpty(0).Max();

    private float Measure(Graphics g, string text, Font font, float width) =>
        g.MeasureString(text.Length > 0 ? text : " ", font, new SizeF(Math.Max(1, width - 2 * CellPaddingX), float.MaxValue), _format).Height
        + 2 * CellPaddingY;

    // ---- kreslenie ----

    private void DrawPage(Graphics g, Rectangle bounds, Layout layout, int page)
    {
        var x = (float)bounds.Left;
        var y = (float)bounds.Top;
        g.DrawString(Title, _title, Brushes.Black, x, y);
        y += g.MeasureString(Title.Length > 0 ? Title : " ", _title).Height;
        if (Subtitle.Length > 0)
        {
            g.DrawString(Subtitle, _font, Brushes.DimGray, x, y);
            y += g.MeasureString(Subtitle, _font).Height;
        }

        y = bounds.Top + layout.TopHeight;
        var tableWidth = layout.Widths.Sum();
        using var line = new Pen(Color.FromArgb(160, 160, 160), 1);
        using var headerFill = new SolidBrush(Color.FromArgb(225, 225, 225));
        using var stripe = new SolidBrush(Color.FromArgb(244, 244, 244));
        BlockKind? previous = null;

        foreach (var block in layout.Pages[page])
        {
            // medzera pred castou, ktora nasleduje za tabulkou predchadzajucej casti (rovnako ako v Paginate)
            if (block.Kind is BlockKind.SectionTitle or BlockKind.Header && previous is BlockKind.Row or BlockKind.Empty)
                y += BlockGap;

            switch (block.Kind)
            {
                case BlockKind.SectionTitle:
                    g.DrawString(Sections[block.Section].Title, _bold, Brushes.Black, x, y);
                    break;
                case BlockKind.Header:
                    g.FillRectangle(headerFill, x, y, tableWidth, block.Height);
                    DrawCells(g, Columns.Select(c => c.Header).ToList(), _bold, x, y, block.Height, layout.Widths);
                    g.DrawRectangle(line, x, y, tableWidth, block.Height);
                    break;
                case BlockKind.Row:
                    // pruh nesmie prekryt ciaru pod predchadzajucim riadkom
                    if (block.Row % 2 == 1)
                        g.FillRectangle(stripe, x, y + 1, tableWidth, block.Height - 1);
                    DrawCells(g, Sections[block.Section].Rows[block.Row], _font, x, y, block.Height, layout.Widths);
                    g.DrawLine(line, x, y + block.Height, x + tableWidth, y + block.Height);
                    g.DrawLine(line, x, y, x, y + block.Height);
                    g.DrawLine(line, x + tableWidth, y, x + tableWidth, y + block.Height);
                    break;
                case BlockKind.Empty:
                    g.DrawString(Resources.Print_Empty, _font, Brushes.DimGray, x + CellPaddingX, y + CellPaddingY);
                    break;
            }

            y += block.Height;
            previous = block.Kind;
        }

        var footerY = bounds.Bottom - layout.FooterHeight + BlockGap;
        g.DrawString(DateTime.Now.ToString("g", CultureInfo.CurrentCulture), _small, Brushes.DimGray, x, footerY);
        var pageText = string.Format(CultureInfo.CurrentCulture, Resources.Print_Page, page + 1, layout.Pages.Count);
        var pageWidth = g.MeasureString(pageText, _small).Width;
        g.DrawString(pageText, _small, Brushes.DimGray, bounds.Right - pageWidth, footerY);
    }

    private void DrawCells(Graphics g, IReadOnlyList<string> values, Font font, float x, float y, float height, float[] widths)
    {
        var columns = Columns;
        using var format = new StringFormat(_format);
        for (var c = 0; c < values.Count; c++)
        {
            format.Alignment = columns[c].Kind switch
            {
                SheetValueKind.Number => StringAlignment.Far,
                SheetValueKind.Time or SheetValueKind.Date => StringAlignment.Center,
                _ => StringAlignment.Near
            };
            var cell = new RectangleF(x + CellPaddingX, y + CellPaddingY, widths[c] - 2 * CellPaddingX, height - 2 * CellPaddingY);
            g.DrawString(values[c], font, Brushes.Black, cell, format);
            x += widths[c];
        }
    }
}
