using System.Linq;
using Blogs.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Blogs.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove the existing BlogDbContext registration
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<BlogDbContext>));
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Use a stable database name to ensure all scopes share the same in-memory database
            var databaseName = "BlogsTestDb_Integration";
            
            // Add InMemory database for tests with a stable name
            services.AddDbContext<BlogDbContext>(options =>
            {
                options.UseInMemoryDatabase(databaseName);
            });

            // Build the service provider and ensure database is created/seeded
            var sp = services.BuildServiceProvider();

            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<BlogDbContext>();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
            DatabaseSeeder.SeedData(db);
        });
    }
}
