namespace KoreForge.DocBook;

class BookRenderer(BookManifest manifest)
{
    // ── Public entry point ───────────────────────────────────────────────────

    public void Generate(string outputPath)
    {
        var document = Document.Create(container =>
        {
            // ── Cover ────────────────────────────────────────────────────────
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(0);
                page.DefaultTextStyle(s => s.FontFamily(Styles.BodyFont));
                page.Content().Element(RenderCover);
            });

            // ── Table of Contents ────────────────────────────────────────────
            container.Page(page =>
            {
                ConfigureBodyPage(page, "Contents");
                page.Content().Column(RenderToc);
            });

            // ── Parts ────────────────────────────────────────────────────────
            int partNum    = 0;
            int chapterNum = 0;

            foreach (var part in manifest.Parts)
            {
                partNum++;

                // Capture loop variables for closures
                var capturedPart       = part;
                var capturedPartNum    = partNum;
                var capturedChapterNum = chapterNum;

                // Part divider page (full-bleed dark page)
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(0);
                    page.DefaultTextStyle(s => s.FontFamily(Styles.BodyFont));
                    page.Content().Element(e => RenderPartPage(e, capturedPartNum, capturedPart.Title));
                });

                // All chapters for this part flow in one page section
                container.Page(page =>
                {
                    ConfigureBodyPage(page, $"Part {Roman(capturedPartNum)}  ·  {capturedPart.Title}");
                    page.Content().Column(col =>
                    {
                        int localNum = capturedChapterNum;
                        bool first   = true;
                        foreach (var chapter in capturedPart.Chapters)
                        {
                            localNum++;
                            if (!first)
                                col.Item().PageBreak();
                            first = false;
                            RenderChapter(col, localNum, chapter);
                        }
                    });
                });

                chapterNum += part.Chapters.Count;
            }
        });

        document.WithMetadata(new DocumentMetadata
        {
            Title    = manifest.Title,
            Author   = "KoreForge",
            Subject  = "KoreForge Ecosystem Reference",
            Keywords = ".NET, KoreForge, Kafka, Metrics, Logging, AppLifecycle, JEX, OData",
        });

        document.GeneratePdf(outputPath);
    }

    // ── Page template ────────────────────────────────────────────────────────

    private void ConfigureBodyPage(PageDescriptor page, string partLabel)
    {
        page.Size(PageSizes.A4);
        page.MarginTop(18, Unit.Millimetre);
        page.MarginBottom(20, Unit.Millimetre);
        page.MarginLeft(25, Unit.Millimetre);
        page.MarginRight(22, Unit.Millimetre);
        page.DefaultTextStyle(s => s.FontFamily(Styles.BodyFont));
        page.Header().Element(e => RenderHeader(e, partLabel));
        page.Footer().Element(RenderFooter);
    }

    private void RenderHeader(IContainer container, string partLabel)
    {
        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem()
                   .Text(manifest.Title)
                   .FontSize(Styles.ChromePt)
                   .FontColor(Styles.ChromeText);

                row.RelativeItem()
                   .AlignRight()
                   .Text(partLabel)
                   .FontSize(Styles.ChromePt)
                   .FontColor(Styles.ChromeText);
            });
            col.Item().PaddingTop(3).LineHorizontal(0.4f).LineColor(Styles.ChromeLine);
            col.Item().Height(6);
        });
    }

    private static void RenderFooter(IContainer container)
    {
        container.Column(col =>
        {
            col.Item().Height(4);
            col.Item().LineHorizontal(0.4f).LineColor(Styles.ChromeLine);
            col.Item().PaddingTop(4).AlignCenter().Text(t =>
            {
                t.DefaultTextStyle(s => s.FontSize(Styles.ChromePt).FontColor(Styles.ChromeText));
                t.CurrentPageNumber();
            });
        });
    }

    // ── Cover page ───────────────────────────────────────────────────────────

    private void RenderCover(IContainer container)
    {
        // Load the logo from docs/KoreForge.png if present
        var logoPath  = Path.Combine(manifest.WorkspaceRoot, "docs", "KoreForge.png");
        byte[]? logo  = File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null;
        if (logo is not null)
            Console.WriteLine($"  Logo      : {logoPath}");

        container
            .Background(Styles.CoverBg)
            .Column(col =>
            {
                // ── Top spacer ────────────────────────────────────────────
                col.Item().Height(44);

                // ── Logo image — centred, 252pt wide (1:1 → 252pt tall) ──
                if (logo is not null)
                {
                    col.Item()
                       .AlignCenter()
                       .Width(252)
                       .Image(logo)
                       .FitWidth();

                    col.Item().Height(32);
                }
                else
                {
                    col.Item().Height(32);
                }

                // ── Yellow accent bar ─────────────────────────────────────
                col.Item().PaddingLeft(55).Column(inner =>
                {
                    inner.Item().Width(48).Height(3).Background(Styles.CoverAccent);
                });

                col.Item().Height(14);

                // ── Title ─────────────────────────────────────────────────
                col.Item().PaddingHorizontal(55).Column(inner =>
                {
                    inner.Item()
                         .Text("KoreForge")
                         .FontSize(Styles.TitlePt)
                         .Bold()
                         .FontColor(Styles.CoverText);

                    inner.Item().Height(2);

                    inner.Item()
                         .Text("Ecosystem Reference")
                         .FontSize(Styles.SubtitlePt)
                         .FontColor(Styles.CoverAccent);   // electric yellow

                    inner.Item().Height(26);

                    inner.Item()
                         .Text(manifest.Subtitle)
                         .FontSize(Styles.TaglinePt)
                         .FontColor(Styles.CoverSubtext);  // cyan

                    inner.Item().Height(10);

                    inner.Item()
                         .Text($"Generated {DateTime.Today:MMMM d, yyyy}")
                         .FontSize(Styles.VersionPt)
                         .FontColor(Styles.CoverSubtext);
                });

                // ── Mid spacer (fills remaining space above footer) ───────
                // A4 = 842pt.  Content above ≈ 44+252+32+3+14+80+2+40+26+18+10+16 ≈ 537pt
                // Footer below ≈ 3+14+18+40 ≈ 75pt  →  spacer = 842-537-75 = 230pt
                col.Item().Height(220);

                // ── Bottom rule + tagline ─────────────────────────────────
                col.Item().PaddingHorizontal(55).Column(inner =>
                {
                    inner.Item().LineHorizontal(0.4f).LineColor(Styles.CoverSubtext);
                    inner.Item().Height(14);
                    inner.Item()
                         .Text("nuget.org/profiles/koreforger  ·  MIT License  ·  .NET 10")
                         .FontSize(10f)
                         .FontColor(Styles.CoverSubtext);
                });

                col.Item().Height(40);
            });
    }

    // ── Part divider page ────────────────────────────────────────────────────

    private static void RenderPartPage(IContainer container, int partNum, string title)
    {
        container
            .Background(Styles.PartBg)
            .Column(col =>
            {
                col.Item().Height(280); // push content to vertical centre

                col.Item().PaddingHorizontal(60).Column(inner =>
                {
                    inner.Item()
                         .Text($"PART {Roman(partNum)}")
                         .FontSize(Styles.PartNumberPt)
                         .FontColor(Styles.PartNumber)
                         .LetterSpacing(0.12f);

                    inner.Item().Height(10);

                    inner.Item()
                         .Text(title)
                         .FontSize(Styles.PartTitlePt)
                         .Bold()
                         .FontColor(Styles.PartText);

                    inner.Item().Height(14);

                    inner.Item().Width(70).Height(3).Background(Styles.PartAccent);
                });
            });
    }

    // ── Table of Contents ────────────────────────────────────────────────────

    private void RenderToc(ColumnDescriptor col)
    {
        // Title
        col.Item().Column(inner =>
        {
            inner.Item()
                 .Text("Contents")
                 .FontSize(Styles.H1Pt)
                 .Bold()
                 .FontColor(Styles.H1Text);
            inner.Item().PaddingTop(3).LineHorizontal(1.5f).LineColor(Styles.H1Rule);
        });
        col.Item().Height(18);

        int partNum    = 0;
        int chapterNum = 0;

        foreach (var part in manifest.Parts)
        {
            partNum++;

            // Part header
            col.Item().PaddingTop(12).PaddingBottom(5).Text(t =>
            {
                t.DefaultTextStyle(s =>
                    s.FontSize(Styles.TocPartPt).Bold()
                     .FontColor(Styles.TocPartText).FontFamily(Styles.BodyFont));
                t.Span($"PART {Roman(partNum)}  ·  {part.Title.ToUpperInvariant()}");
            });

            foreach (var chapter in part.Chapters)
            {
                chapterNum++;

                // Chapter row
                col.Item().PaddingLeft(12).PaddingBottom(2).Row(row =>
                {
                    row.ConstantItem(24)
                       .Text($"{chapterNum}.")
                       .FontSize(Styles.TocChapterPt)
                       .FontColor(Styles.MutedText);

                    row.RelativeItem()
                       .Text(chapter.Title)
                       .FontSize(Styles.TocChapterPt)
                       .FontColor(Styles.TocChapterText);
                });

                // Sections (only when more than one)
                if (chapter.Sections.Count > 1)
                {
                    foreach (var section in chapter.Sections)
                    {
                        col.Item().PaddingLeft(48).PaddingBottom(1).Text(t =>
                        {
                            t.DefaultTextStyle(s =>
                                s.FontSize(Styles.TocSectionPt)
                                 .FontColor(Styles.TocSectionText)
                                 .FontFamily(Styles.BodyFont));
                            t.Span("· ");
                            t.Span(section.Title);
                        });
                    }
                }
            }
        }
    }

    // ── Chapter ──────────────────────────────────────────────────────────────

    private static void RenderChapter(ColumnDescriptor col, int chapterNum, BookChapter chapter)
    {
        // Chapter number label
        col.Item()
           .Text($"Chapter {chapterNum}")
           .FontSize(Styles.ChapterNumPt)
           .FontColor(Styles.MutedText);

        col.Item().Height(3);

        // Chapter title + rule
        col.Item().Column(inner =>
        {
            inner.Item()
                 .Text(chapter.Title)
                 .FontSize(Styles.H1Pt)
                 .Bold()
                 .FontColor(Styles.H1Text);
            inner.Item().PaddingTop(4).LineHorizontal(1.5f).LineColor(Styles.H1Rule);
        });

        col.Item().Height(16);

        // Sections
        bool firstSection = true;
        int  sectionCount = chapter.Sections.Count;

        foreach (var section in chapter.Sections)
        {
            if (!File.Exists(section.FilePath))
            {
                Console.WriteLine($"  SKIP (not found): {section.FilePath}");
                firstSection = false;
                continue;
            }

            // Divider between sections (subtle rule, skip before first)
            if (!firstSection && sectionCount > 1)
            {
                col.Item().PaddingVertical(10).LineHorizontal(0.3f).LineColor(Styles.ChromeLine);
            }
            firstSection = false;

            var markdown = File.ReadAllText(section.FilePath);
            MarkdownConverter.Render(col, markdown);
        }
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static string Roman(int n) => n switch
    {
        1 => "I", 2 => "II", 3 => "III", 4 => "IV", 5 => "V",
        6 => "VI", 7 => "VII", 8 => "VIII", 9 => "IX", 10 => "X",
        _ => n.ToString()
    };
}
