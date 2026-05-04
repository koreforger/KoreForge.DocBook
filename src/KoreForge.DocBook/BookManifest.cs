namespace KoreForge.DocBook;

record BookSection(string Title, string FilePath);
record BookChapter(string Id, string Title, List<BookSection> Sections);
record BookPart(string Title, List<BookChapter> Chapters);

class BookManifest
{
    public string WorkspaceRoot { get; }
    public string Title         => "KoreForge Ecosystem Reference";
    public string Subtitle      => ".NET 10 · Open Source Ecosystem";
    public string Version       { get; }
    public IReadOnlyList<BookPart> Parts { get; }

    public BookManifest(string workspaceRoot)
    {
        WorkspaceRoot = workspaceRoot;
        Version       = ReadVersion(workspaceRoot);
        Parts         = BuildManifest(workspaceRoot);
    }

    // ── Path helpers ────────────────────────────────────────────────────────

    private static string Intro(string root, string file)
        => Path.Combine(root, "docs", "ecosystem", "Introduction", file);

    private static string Eco(string root, string repo, string file)
        => Path.Combine(root, "eco-system", repo, "doc", file);

    // ── Version extraction ───────────────────────────────────────────────────

    private static string ReadVersion(string root)
    {
        try
        {
            var json  = File.ReadAllText(Path.Combine(root, "builder.config.json"));
            var match = System.Text.RegularExpressions.Regex.Match(
                json, @"""packageVersion""\s*:\s*""([^""]+)""");
            return match.Success ? match.Groups[1].Value : "1.0.0";
        }
        catch { return "1.0.0"; }
    }

    // ── Manifest ─────────────────────────────────────────────────────────────

    private static List<BookPart> BuildManifest(string root) =>
    [
        // ── PART I: INTRODUCTION ────────────────────────────────────────────
        new("Introduction",
        [
            new("intro", "What is KoreForge?",
            [
                new("Overview",            Intro(root, "00-Introduction.md")),
            ]),
            new("architecture", "Architecture & Design Principles",
            [
                new("Architecture",        Intro(root, "01-Architecture.md")),
            ]),
        ]),

        // ── PART II: FOUNDATION ─────────────────────────────────────────────
        new("Foundation",
        [
            new("time", "KoreForge.Time — Clock Abstraction",
            [
                new("Overview",            Intro(root, "10-Time.md")),
            ]),
            new("jex", "KoreForge.Jex — Expression Engine",
            [
                new("Overview",            Intro(root, "11-Jex.md")),
                new("Language Guide",      Eco(root,  "KoreForge.Jex", "language-guide.md")),
                new("Specification",       Eco(root,  "KoreForge.Jex", "specification.md")),
                new("User Guide",          Eco(root,  "KoreForge.Jex", "user-guide.md")),
                new("Developer Guide",     Eco(root,  "KoreForge.Jex", "developer-guide.md")),
                new("Installation Guide",  Eco(root,  "KoreForge.Jex", "installation-guide.md")),
                new("CLI Tool",            Intro(root, "11a-Jex-Cli.md")),
                new("VS Code Extension",   Intro(root, "11b-Jex-VSCode.md")),
                new("Language Server",     Intro(root, "11c-Jex-LanguageServer.md")),
            ]),
            new("json", "KoreForge.Json — JSON Utilities",
            [
                new("Overview",            Intro(root, "12-Json.md")),
            ]),
            new("data", "KoreForge.Data — EF Core Patterns",
            [
                new("User Guide",          Eco(root, "KoreForge.Data", "user-guide.md")),
                new("Developer Guide",     Eco(root, "KoreForge.Data", "developer-guide.md")),
            ]),
            new("settings", "KoreForge.Settings — Runtime Configuration",
            [
                new("Overview",            Intro(root, "50-Settings.md")),
            ]),
            new("odata", "KoreForge.OData — Query Endpoints",
            [
                new("Overview",            Intro(root, "52-OData.md")),
                new("User Guide",          Eco(root, "KoreForge.OData", "user-guide.md")),
                new("Security Guide",      Eco(root, "KoreForge.OData", "security-guide.md")),
            ]),
        ]),

        // ── PART III: OBSERVABILITY ─────────────────────────────────────────
        new("Observability",
        [
            new("metrics", "KoreForge.Metrics — Metrics Collection",
            [
                new("Overview",              Intro(root, "20-Metrics.md")),
                new("Specification",         Eco(root, "KoreForge.Metrics", "specification.md")),
                new("Architecture",          Eco(root, "KoreForge.Metrics", "architecture-overview.md")),
                new("Configuration",         Eco(root, "KoreForge.Metrics", "configuration-reference.md")),
                new("Developer Guide",       Eco(root, "KoreForge.Metrics", "developer-guide.md")),
                new("Testing Guide",         Eco(root, "KoreForge.Metrics", "testing-guide.md")),
                new("Operations Guide",      Eco(root, "KoreForge.Metrics", "operations-guide.md")),
            ]),
            new("metrics-aspnet", "KoreForge.Metrics.AspNet — ASP.NET Integration",
            [
                new("Overview",              Intro(root, "20a-Metrics-AspNet.md")),
                new("Specification",         Eco(root, "KoreForge.Metrics.AspNet", "specification.md")),
                new("Architecture",          Eco(root, "KoreForge.Metrics.AspNet", "architecture-overview.md")),
                new("Configuration",         Eco(root, "KoreForge.Metrics.AspNet", "configuration-reference.md")),
                new("Developer Guide",       Eco(root, "KoreForge.Metrics.AspNet", "developer-guide.md")),
                new("Testing Guide",         Eco(root, "KoreForge.Metrics.AspNet", "testing-guide.md")),
                new("Operations Guide",      Eco(root, "KoreForge.Metrics.AspNet", "operations-guide.md")),
            ]),
            new("logging", "KoreForge.Logging — Structured Logging",
            [
                new("Overview",              Intro(root, "21-Logging.md")),
                new("Specification",         Eco(root, "KoreForge.Logging", "specification.md")),
                new("User Guide",            Eco(root, "KoreForge.Logging", "user-guide.md")),
                new("Developer Guide",       Eco(root, "KoreForge.Logging", "developer-guide.md")),
            ]),
            new("logging-serilog", "KoreForge.Logging.Serilog — Serilog Sink",
            [
                new("Overview",              Intro(root, "21a-Logging-Serilog.md")),
                new("Specification",         Eco(root, "KoreForge.Logging.Serilog", "specification.md")),
                new("User Guide",            Eco(root, "KoreForge.Logging.Serilog", "user-guide.md")),
            ]),
        ]),

        // ── PART IV: APPLICATION LAYER ──────────────────────────────────────
        new("Application Layer",
        [
            new("processing", "KoreForge.Processing — Pipeline Engine",
            [
                new("Overview",            Intro(root, "30-Processing.md")),
            ]),
            new("applifecycle", "KoreForge.AppLifecycle — Application Lifecycle",
            [
                new("Overview",            Intro(root, "31-AppLifecycle.md")),
                new("Specification",       Eco(root, "KoreForge.AppLifecycle", "specification.md")),
                new("User Guide",          Eco(root, "KoreForge.AppLifecycle", "user-guide.md")),
                new("Developer Guide",     Eco(root, "KoreForge.AppLifecycle", "developer-guide.md")),
                new("Walkthrough",         Eco(root, "KoreForge.AppLifecycle", "walkthrough.md")),
            ]),
            new("kafka", "KoreForge.Kafka — Kafka Integration",
            [
                new("Overview",            Intro(root, "40-Kafka.md")),
                new("User Guide",          Eco(root, "KoreForge.Kafka", "user-guide.md")),
                new("Admin Client",        Eco(root, "KoreForge.Kafka", "admin-client.md")),
            ]),
            new("web", "KoreForge.Web — Web Hosting",
            [
                new("Overview",            Intro(root, "41-Web.md")),
                new("Specification",       Eco(root, "KoreForge.Web", "specification.md")),
                new("Developer Guide",     Eco(root, "KoreForge.Web", "developer-guide.md")),
            ]),
        ]),

        // ── PART V: TOOLING & TEMPLATES ─────────────────────────────────────
        new("Tooling & Templates",
        [
            new("scripts", "KoreForge.Scripts — Builder System",
            [
                new("Overview",            Intro(root, "90-Tools-and-Scripts.md")),
                new("Specification",       Eco(root, "KoreForge.Scripts", "specification.md")),
                new("Design Notes",        Eco(root, "KoreForge.Scripts", "design-notes.md")),
            ]),
            new("templates", "KoreForge.Templates — Project Templates",
            [
                new("Overview",            Intro(root, "53-Templates.md")),
            ]),
        ]),
    ];
}
