namespace Khata.Api.Infrastructure.Repository.Tests.Fixtures;

/// <summary>
/// Ensures EF Core migrations are present for code-first PostgreSQL.
/// </summary>
public class RepositoryTestMarker
{
    [Fact]
    public void MigrationsFolder_Exists()
    {
        var root = FindRepoRoot();
        var migrations = Path.Combine(
            root,
            "Khata.Api.Infrastructure",
            "PersistentAdapters",
            "PostgreSQL",
            "Migrations");

        Assert.True(Directory.Exists(migrations), $"Migrations folder missing at {migrations}");
        Assert.Contains(
            Directory.GetFiles(migrations, "*.cs"),
            f => Path.GetFileName(f).Contains("InitialCreate", StringComparison.Ordinal));
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Khata.Api.sln")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException("Repository root not found.");
    }
}
