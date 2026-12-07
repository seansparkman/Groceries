namespace Groceries.UITests;

internal static class RepoPaths
{
    /// <summary>The folder that holds Groceries.slnx, found by walking up from the test output.</summary>
    public static string Root
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Groceries.slnx")))
                dir = dir.Parent;

            return dir?.FullName ?? throw new InvalidOperationException("Couldn't find Groceries.slnx above the test output.");
        }
    }

    public static string FromEnvironmentOr(string variable, string fallback) =>
        Environment.GetEnvironmentVariable(variable) is { Length: > 0 } value ? value : fallback;
}
