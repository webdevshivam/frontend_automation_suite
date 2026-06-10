namespace UITestAutomation.Infrastructure.Helpers;

public static class PathResolver
{
    public static string GetProjectRoot()
    {
        var directory = AppContext.BaseDirectory;

        for (var i = 0; i < 6 && directory is not null; i++)
        {
            if (File.Exists(Path.Combine(directory, "UITestAutomation.csproj")))
            {
                return directory;
            }

            directory = Directory.GetParent(directory)?.FullName;
        }

        return AppContext.BaseDirectory;
    }

    public static string Resolve(string relativeOrAbsolutePath) =>
        Path.IsPathRooted(relativeOrAbsolutePath)
            ? relativeOrAbsolutePath
            : Path.GetFullPath(Path.Combine(GetProjectRoot(), relativeOrAbsolutePath));
}
