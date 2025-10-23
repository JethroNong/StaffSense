using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace StaffSense.Web.Data;

public sealed class StaffSenseDbContextFactory : IDesignTimeDbContextFactory<StaffSenseDbContext>
{
    public StaffSenseDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=StaffSenseDemo;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False";

        var optionsBuilder = new DbContextOptionsBuilder<StaffSenseDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new StaffSenseDbContext(optionsBuilder.Options);
    }
}
