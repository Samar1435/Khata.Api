namespace Khata.Api.Infrastructure.Repository.Tests.Fixtures;

/// <summary>
/// Marker for repository tests. Wire Postgres connection + SP scripts from
/// PersistentAdapters/PostgreSQL/Scripts before enabling live DB tests.
/// </summary>
public class RepositoryTestMarker
{
    [Fact]
    public void ScriptsFolder_Exists()
    {
        var root = FindRepoRoot();
        var scripts = Path.Combine(root, "src", "api", "Khata.Api.Infrastructure", "PersistentAdapters", "PostgreSQL", "Scripts");
        Assert.True(Directory.Exists(scripts));
        Assert.Contains(Directory.GetFiles(scripts, "*.sql"), f => f.EndsWith("001_schema.sql"));
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "README.md")) && Directory.Exists(Path.Combine(dir.FullName, "src")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException("Repository root not found.");
    }
}
