using Microsoft.Extensions.Configuration;

namespace TourAgency.Configuration;

public class ConfigurationManager
{
    public static IConfiguration Configuration { get; set; }

    static ConfigurationManager()
    {
        Configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("/Users/ketipaikidze/RiderProjects/TourAgency.Api/TourAgency.Configuration/AppSettings.json", optional: false)
            .Build();
    }
}