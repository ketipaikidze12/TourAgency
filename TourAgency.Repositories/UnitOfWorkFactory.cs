using Microsoft.EntityFrameworkCore;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories;

public static class UnitOfWorkFactory
{
    public static IUnitOfWork Create(string connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        var options = new DbContextOptionsBuilder<TourAgencyDbContext>()
            .UseSqlServer(connection)
            .Options;

        return new UnitOfWork(new TourAgencyDbContext(options));
    }

}


