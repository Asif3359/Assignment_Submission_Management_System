using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Assignment_Submission_Management_System.Data;

namespace Assignment_Submission_Management_System.Tests.Helpers;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // 1. Set the environment so Program.cs uses In‑Memory
        builder.UseEnvironment("Testing");

        // 2. Override the DbContext to use a **unique** database name
        builder.ConfigureServices(services =>
        {
            // Remove the default DbContext registration (added by Program.cs)
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            // Add a new DbContext with a unique in‑memory database name
            var dbName = "TestDb_" + Guid.NewGuid().ToString();
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(dbName));

            // 3. Seed test data
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            TestDataSeeder.Seed(db);
        });
    }
}