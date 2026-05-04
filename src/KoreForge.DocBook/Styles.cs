namespace KoreForge.DocBook;

static class Styles
{
    // ── Cover ────────────────────────────────────────────────────────────────
    public const string CoverBg       = "#000000";   // pure black — matches logo
    public const string CoverAccent   = "#FFFF00";   // electric yellow — logo dominant
    public const string CoverText     = "#FFFFFF";   // pure white
    public const string CoverSubtext  = "#00FFFF";   // cyan — logo secondary

    // ── Part divider ─────────────────────────────────────────────────────────
    public const string PartBg        = "#0A0A0A";   // near-black
    public const string PartText      = "#FFFFFF";
    public const string PartAccent    = "#FFFF00";   // electric yellow
    public const string PartNumber    = "#AAAAAA";   // lighter gray for dark bg

    // ── Body text ────────────────────────────────────────────────────────────
    public const string BodyText      = "#1a1a2e";
    public const string MutedText     = "#6a737d";
    public const string AccentLink    = "#0366d6";

    // ── Headings ─────────────────────────────────────────────────────────────
    public const string H1Text        = "#000000";
    public const string H1Rule        = "#FFCC00";   // warm gold-yellow (works on white)
    public const string H2Text        = "#1a1a1a";
    public const string H3Text        = "#2d2d2d";
    public const string H4Text        = "#666666";

    // ── Code ─────────────────────────────────────────────────────────────────
    public const string CodeBg        = "#f6f8fa";
    public const string CodeBorder    = "#d1d5da";
    public const string CodeText      = "#24292e";

    // ── Tables ───────────────────────────────────────────────────────────────
    public const string TableHeaderBg = "#f6f8fa";
    public const string TableBorder   = "#dfe2e5";

    // ── Blockquote ───────────────────────────────────────────────────────────
    public const string BlockquoteBar = "#FFCC00";   // gold-yellow bar
    public const string BlockquoteText = "#6a737d";

    // ── Page chrome ──────────────────────────────────────────────────────────
    public const string ChromeLine    = "#e1e4e8";
    public const string ChromeText    = "#959da5";

    // ── TOC ──────────────────────────────────────────────────────────────────
    public const string TocPartText    = "#0d1117";
    public const string TocChapterText = "#1b1f23";
    public const string TocSectionText = "#6a737d";
    public const string TocDotText     = "#c6cdd5";

    // ── Font families ────────────────────────────────────────────────────────
    public const string BodyFont = "Lato";

    // ── Font sizes (points) ──────────────────────────────────────────────────
    public const float TitlePt       = 60f;
    public const float SubtitlePt    = 28f;
    public const float TaglinePt     = 14f;
    public const float VersionPt     = 11f;

    public const float PartNumberPt  = 13f;
    public const float PartTitlePt   = 32f;

    public const float ChapterNumPt  = 10f;
    public const float H1Pt          = 22f;
    public const float H2Pt          = 17f;
    public const float H3Pt          = 13f;
    public const float H4Pt          = 11.5f;

    public const float BodyPt        = 10.5f;
    public const float CodePt        = 9f;

    public const float TocPartPt     = 12f;
    public const float TocChapterPt  = 10.5f;
    public const float TocSectionPt  = 9.5f;

    public const float ChromePt      = 7.5f;
}
