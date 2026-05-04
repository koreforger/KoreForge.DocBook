using KoreForge.DocBook;

QuestPDF.Settings.License = LicenseType.Community;
QuestPDF.Settings.EnableDebugging = false;

FontRegistration.Register();

var workspace = args.Length > 0 ? args[0] : FindWorkspaceRoot();
var outputPath = args.Length > 1
    ? args[1]
    : Path.Combine(workspace, "artifacts", "KoreForge-Reference.pdf");

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath))!);

Console.WriteLine("Assembling KoreForge Ecosystem Reference...");
Console.WriteLine($"  Workspace : {workspace}");
Console.WriteLine($"  Output    : {outputPath}");
Console.WriteLine();

var manifest = new BookManifest(workspace);
var renderer = new BookRenderer(manifest);
renderer.Generate(outputPath);

Console.WriteLine();
Console.WriteLine($"Done → {outputPath}");

static string FindWorkspaceRoot()
{
    var dir = AppContext.BaseDirectory;
    while (dir is not null)
    {
        if (File.Exists(Path.Combine(dir, "builder.config.json")))
            return dir;
        dir = Path.GetDirectoryName(dir);
    }
    throw new InvalidOperationException(
        "Could not locate workspace root (builder.config.json not found).\n" +
        "Pass the workspace path as the first argument: KoreForge.DocBook <workspace> [output.pdf]");
}
