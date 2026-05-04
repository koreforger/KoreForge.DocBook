using Markdig;
using Markdig.Extensions.Tables;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace KoreForge.DocBook;

static class MarkdownConverter
{
    private static readonly MarkdownPipeline Pipeline =
        new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();

    /// <summary>
    /// Parses <paramref name="markdown"/> and appends its content to <paramref name="column"/>.
    /// </summary>
    /// <param name="headingOffset">
    /// Shift all heading levels down by this amount.
    /// 1 means H1 in the markdown becomes H2 in the rendered PDF, keeping chapter
    /// headings visually dominant over section content.
    /// </param>
    public static void Render(ColumnDescriptor column, string markdown, int headingOffset = 1)
    {
        var doc = Markdown.Parse(markdown, Pipeline);
        foreach (var block in doc)
            RenderBlock(column, block, headingOffset, listDepth: 0);
    }

    // ── Block rendering ──────────────────────────────────────────────────────

    private static void RenderBlock(
        ColumnDescriptor column, Block block, int headingOffset, int listDepth)
    {
        switch (block)
        {
            case HeadingBlock heading:
                RenderHeading(column, heading, headingOffset);
                break;

            case ParagraphBlock para:
                column.Item()
                    .PaddingBottom(5)
                    .Text(text =>
                    {
                        text.DefaultTextStyle(s =>
                            s.FontSize(Styles.BodyPt).FontColor(Styles.BodyText).FontFamily(Styles.BodyFont));
                        if (para.Inline is not null)
                            RenderInlines(text, para.Inline, bold: false, italic: false);
                    });
                break;

            case FencedCodeBlock fenced:
                RenderFencedCode(column, fenced);
                break;

            case CodeBlock code:
                RenderFencedCode(column, code);
                break;

            case ListBlock list:
                RenderList(column, list, headingOffset, listDepth);
                break;

            case QuoteBlock quote:
                RenderBlockquote(column, quote, headingOffset);
                break;

            case ThematicBreakBlock:
                column.Item()
                    .PaddingVertical(8)
                    .LineHorizontal(0.5f)
                    .LineColor(Styles.TableBorder);
                break;

            case Table table:
                RenderTable(column, table);
                break;

            // LinkReferenceDefinitionGroup, HtmlBlock, etc. — intentionally skipped
        }
    }

    // ── Headings ─────────────────────────────────────────────────────────────

    private static void RenderHeading(ColumnDescriptor column, HeadingBlock heading, int headingOffset)
    {
        var level = Math.Clamp(heading.Level + headingOffset, 1, 4);
        var (size, color, topPad, botPad) = level switch
        {
            1 => (Styles.H1Pt, Styles.H1Text, 18f, 6f),
            2 => (Styles.H2Pt, Styles.H2Text, 14f, 4f),
            3 => (Styles.H3Pt, Styles.H3Text, 10f, 3f),
            _ => (Styles.H4Pt, Styles.H4Text, 8f,  2f),
        };

        column.Item().PaddingTop(topPad).Column(inner =>
        {
            inner.Item().Text(text =>
            {
                text.DefaultTextStyle(s =>
                    s.FontSize(size).FontColor(color).Bold().FontFamily(Styles.BodyFont));
                if (heading.Inline is not null)
                    RenderInlines(text, heading.Inline, bold: true, italic: false);
            });
            if (level == 1)
                inner.Item().PaddingTop(3).LineHorizontal(1.5f).LineColor(Styles.H1Rule);
        });
        column.Item().Height(botPad);
    }

    // ── Code blocks ──────────────────────────────────────────────────────────

    private static void RenderFencedCode(ColumnDescriptor column, LeafBlock code)
    {
        var lines = code.Lines;
        var sb    = new System.Text.StringBuilder();
        for (int i = 0; i < lines.Count; i++)
        {
            if (i > 0) sb.Append('\n');
            sb.Append(lines.Lines[i].Slice.ToString());
        }
        var text = sb.ToString().TrimEnd();
        if (string.IsNullOrEmpty(text)) return;

        column.Item()
            .PaddingVertical(6)
            .Border(1)
            .BorderColor(Styles.CodeBorder)
            .Background(Styles.CodeBg)
            .Padding(10)
            .Text(t =>
            {
                t.DefaultTextStyle(s =>
                    s.FontSize(Styles.CodePt)
                     .FontColor(Styles.CodeText)
                     .FontFamily(FontRegistration.CodeFont)
                     .LineHeight(1.45f));
                t.Span(text);
            });
    }

    // ── Lists ────────────────────────────────────────────────────────────────

    private static void RenderList(
        ColumnDescriptor column, ListBlock list, int headingOffset, int listDepth)
    {
        int itemIndex = 1;
        foreach (var rawItem in list)
        {
            if (rawItem is not ListItemBlock item) continue;

            var bullet = list.IsOrdered ? $"{itemIndex}." : "•";
            itemIndex++;

            column.Item()
                .PaddingLeft(listDepth * 14f)
                .PaddingBottom(2)
                .Row(row =>
                {
                    row.ConstantItem(20)
                       .PaddingTop(0.5f)
                       .Text(t =>
                       {
                           t.DefaultTextStyle(s =>
                               s.FontSize(Styles.BodyPt).FontColor(Styles.MutedText).FontFamily(Styles.BodyFont));
                           t.Span(bullet);
                       });

                    row.RelativeItem().Column(itemCol =>
                    {
                        bool first = true;
                        foreach (var block in item)
                        {
                            if (first && block is ParagraphBlock para)
                            {
                                itemCol.Item().Text(t =>
                                {
                                    t.DefaultTextStyle(s =>
                                        s.FontSize(Styles.BodyPt).FontColor(Styles.BodyText).FontFamily(Styles.BodyFont));
                                    if (para.Inline is not null)
                                        RenderInlines(t, para.Inline, false, false);
                                });
                                first = false;
                            }
                            else
                            {
                                RenderBlock(itemCol, block, headingOffset, listDepth + 1);
                                first = false;
                            }
                        }
                    });
                });
        }
    }

    // ── Blockquotes ──────────────────────────────────────────────────────────

    private static void RenderBlockquote(
        ColumnDescriptor column, QuoteBlock quote, int headingOffset)
    {
        column.Item()
            .PaddingVertical(6)
            .BorderLeft(3)
            .BorderColor(Styles.BlockquoteBar)
            .PaddingLeft(14)
            .Column(inner =>
            {
                foreach (var block in quote)
                    RenderBlock(inner, block, headingOffset, listDepth: 0);
            });
    }

    // ── Tables ───────────────────────────────────────────────────────────────

    private static void RenderTable(ColumnDescriptor column, Table table)
    {
        var rows = table.Cast<TableRow>().ToList();
        if (rows.Count == 0) return;

        var colCount = table.ColumnDefinitions?.Count
            ?? (rows[0].Count > 0 ? rows[0].Count : 1);

        column.Item().PaddingVertical(8).Table(t =>
        {
            t.ColumnsDefinition(def =>
            {
                for (int i = 0; i < colCount; i++)
                    def.RelativeColumn();
            });

            bool headerDone = false;
            foreach (var row in rows)
            {
                if (!headerDone && row.IsHeader)
                {
                    var cells = row.Cast<TableCell>().ToList();
                    t.Header(h =>
                    {
                        foreach (var cell in cells)
                        {
                            var cellText = ExtractCellText(cell);
                            h.Cell()
                             .Background(Styles.TableHeaderBg)
                             .Border(1).BorderColor(Styles.TableBorder)
                             .Padding(5)
                             .Text(tx =>
                             {
                                 tx.DefaultTextStyle(s =>
                                     s.FontSize(Styles.BodyPt - 0.5f).Bold().FontFamily(Styles.BodyFont));
                                 tx.Span(cellText);
                             });
                        }
                    });
                    headerDone = true;
                }
                else
                {
                    headerDone = true;
                    foreach (var cell in row.Cast<TableCell>())
                    {
                        var cellText = ExtractCellText(cell);
                        t.Cell()
                         .Border(1).BorderColor(Styles.TableBorder)
                         .Padding(5)
                         .Text(tx =>
                         {
                             tx.DefaultTextStyle(s =>
                                 s.FontSize(Styles.BodyPt - 0.5f).FontFamily(Styles.BodyFont));
                             tx.Span(cellText);
                         });
                    }
                }
            }
        });
    }

    private static string ExtractCellText(TableCell cell)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var block in cell)
        {
            if (block is ParagraphBlock para && para.Inline is not null)
                foreach (var inline in para.Inline)
                    AppendInlineText(sb, inline);
        }
        return sb.ToString();
    }

    private static void AppendInlineText(System.Text.StringBuilder sb, Inline inline)
    {
        switch (inline)
        {
            case LiteralInline lit:
                sb.Append(lit.Content);
                break;
            case CodeInline code:
                sb.Append(code.Content);
                break;
            case EmphasisInline emph:
                foreach (var child in emph) AppendInlineText(sb, child);
                break;
            case ContainerInline container:
                foreach (var child in container) AppendInlineText(sb, child);
                break;
        }
    }

    // ── Inline rendering ─────────────────────────────────────────────────────

    private static void RenderInlines(
        TextDescriptor text, ContainerInline container, bool bold, bool italic)
    {
        foreach (var inline in container)
        {
            switch (inline)
            {
                case LiteralInline lit:
                {
                    var span = text.Span(lit.Content.ToString()).FontFamily(Styles.BodyFont);
                    if (bold)   span = span.Bold();
                    if (italic) span = span.Italic();
                    break;
                }

                case CodeInline code:
                    text.Span(code.Content)
                        .FontFamily(FontRegistration.CodeFont)
                        .FontSize(Styles.CodePt)
                        .FontColor(Styles.CodeText);
                    break;

                case EmphasisInline emph:
                    RenderInlines(
                        text, emph,
                        bold   || emph.DelimiterCount >= 2,
                        italic || emph.DelimiterCount == 1);
                    break;

                case LinkInline link:
                    RenderInlines(text, link, bold, italic);
                    if (!string.IsNullOrEmpty(link.Url)
                        && link.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        text.Span($" ({link.Url})")
                            .FontSize(Styles.BodyPt - 1.5f)
                            .FontColor(Styles.MutedText);
                    }
                    break;

                case AutolinkInline autolink:
                    text.Span(autolink.Url).FontColor(Styles.AccentLink);
                    break;

                case HtmlEntityInline entity:
                    text.Span(entity.Transcoded.ToString());
                    break;

                case LineBreakInline lb:
                    text.Span(lb.IsHard ? "\n" : " ");
                    break;

                // HtmlInline, SoftlineBreakInline, etc. — intentionally skipped
            }
        }
    }
}
