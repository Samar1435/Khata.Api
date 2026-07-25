using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL;

public class KhataDbContextFactory : IDesignTimeDbContextFactory<KhataDbContext>
{
    public KhataDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<KhataDbContext>();
        var connectionString = Environment.GetEnvironmentVariable("KHATA_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            connectionString = "Host=localhost;Port=5432;Database=khata;Username=khata;Password=khata";
        }

        optionsBuilder.UseNpgsql(connectionString);
        return new KhataDbContext(optionsBuilder.Options);
    }
}
