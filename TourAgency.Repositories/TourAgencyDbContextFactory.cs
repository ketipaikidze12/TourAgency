using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TourAgency.Repositories;

public class TourAgencyDbContextFactory
    : IDesignTimeDbContextFactory<TourAgencyDbContext>
{
    public TourAgencyDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile(
                "/Users/ketipaikidze/RiderProjects/TourAgency.Api/TourAgency.Configuration/AppSettings.json",
                optional: false)
            .Build();

        var connectionString = configuration
            .GetConnectionString("TourAgency");

        var options = new DbContextOptionsBuilder<TourAgencyDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new TourAgencyDbContext(options);
    }
}