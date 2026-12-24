using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TourAgency.Repositories;
using TourAgency.Repositories.Interfaces;
using TourAgency.Configuration;
using ConfigurationManager = TourAgency.Configuration.ConfigurationManager;


namespace TourAgency.Tests;

public class TourAgencyTestBase
{
    protected TourAgencyDbContext DbContext;
    protected IUnitOfWork UnitOfWork;
    [SetUp]
    public void Setup()
    {
        DbContext = new TourAgencyDbContext(GetDbOptions());
        UnitOfWork = UnitOfWorkFactory.Create(ConfigurationManager.Configuration["ConnectionStrings:TourAgencyTests"]!);
    }
    
    [TearDown]
    public void TearDown()
    {
        DbContext?.Dispose();
        if (UnitOfWork is IDisposable disposable) 
            disposable.Dispose();
        
    }
    
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        using var context = new TourAgencyDbContext(GetDbOptions());
        context.Database.EnsureCreated();
        var seeder = new Dbseeder(context);
        seeder.ClearDatabase();
        seeder.SeedDatabase();
    }
    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        using var context = new TourAgencyDbContext(GetDbOptions());
        var seeder = new Dbseeder(context);
        seeder.ClearDatabase();
    }
    
    private DbContextOptions<TourAgencyDbContext> GetDbOptions() => new DbContextOptionsBuilder<TourAgencyDbContext>()
        .UseSqlServer(ConfigurationManager.Configuration["ConnectionStrings:TourAgencyTests"]).Options;
    
}


