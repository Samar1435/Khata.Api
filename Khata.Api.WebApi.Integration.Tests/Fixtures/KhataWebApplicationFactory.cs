using Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Khata.Api.WebApi.Integration.Tests.Fixtures;

public class KhataWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<KhataDbContext>)
                            || d.ServiceType == typeof(KhataDbContext))
                .ToList();
            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<KhataDbContext>(options =>
            {
                options.UseInMemoryDatabase("KhataIntegrationTests");
            });
        });

        builder.UseEnvironment("Development");
    }
}
