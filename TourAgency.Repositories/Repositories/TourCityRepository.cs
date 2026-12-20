using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal class TourCityRepository : BaseRepository<TourCity>, ITourCityRepository
{
    public TourCityRepository(TourAgencyDbContext context) : base(context)
    {
    }
}