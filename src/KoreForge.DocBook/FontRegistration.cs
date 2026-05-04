namespace KoreForge.DocBook;

static class FontRegistration
{
    public static string CodeFont { get; private set; } = Styles.BodyFont;

    public static void Register()
    {
        // Try common monospace fonts by known OS paths.
        // QuestPDF uses its own rendering — system fonts must be registered explicitly.
        var candidates = new[]
        {
            (Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "consola.ttf"),  "Consolas"),
            (Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "cour.ttf"),     "Courier New"),
            ("/usr/share/fonts/truetype/liberation/LiberationMono-Regular.ttf",                         "Liberation Mono"),
            ("/usr/share/fonts/truetype/dejavu/DejaVuSansMono.ttf",                                     "DejaVu Sans Mono"),
            ("/System/Library/Fonts/Monaco.ttf",                                                         "Monaco"),
        };

        foreach (var (path, family) in candidates)
        {
            if (!File.Exists(path)) continue;
            try
            {
                FontManager.RegisterFontWithCustomName(family, File.OpenRead(path));
                CodeFont = family;
                Console.WriteLine($"  Code font : {family}");
                return;
            }
            catch
            {
                // try next
            }
        }

        Console.WriteLine("  Code font : Lato (monospace font not found — code blocks will use body font)");
    }
}
