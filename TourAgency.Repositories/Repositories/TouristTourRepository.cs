using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal class TouristTourRepository : BaseRepository<TouristTour>, ITouristTourRepository
{
    public TouristTourRepository(TourAgencyDbContext context) : base(context)
    {
    }
}