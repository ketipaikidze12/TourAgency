using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal class TouristRepository : BaseRepository<Tourist>, ITouristRepository
{
    public TouristRepository(TourAgencyDbContext context) : base(context)
    {
    }
}