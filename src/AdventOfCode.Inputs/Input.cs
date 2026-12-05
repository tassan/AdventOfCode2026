namespace AdventOfCode.Inputs;

/// <summary>
/// Locates puzzle input files under <c>assets/day{N}/</c> at the repository root.
/// </summary>
public static class Input
{
    private const string SolutionFile = "AdventOfCode2026.slnx";

    private static readonly Lazy<string> AssetsDir = new(FindAssetsDir);

    public static string PathFor(int day, string fileName = "input.txt") =>
        Path.Combine(AssetsDir.Value, $"day{day}", fileName);

    public static bool Exists(int day, string fileName = "input.txt") => File.Exists(PathFor(day, fileName));

    /// <summary>Reads the whole file, normalizing line endings to '\n' and trimming the trailing newline.</summary>
    public static string Read(int day, string fileName = "input.txt") =>
        File.ReadAllText(PathFor(day, fileName)).ReplaceLineEndings("\n").TrimEnd('\n');

    private static string FindAssetsDir()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, SolutionFile)))
                return Path.Combine(dir.FullName, "assets");
        }

        throw new DirectoryNotFoundException($"Could not find {SolutionFile} above {AppContext.BaseDirectory}");
    }
}
