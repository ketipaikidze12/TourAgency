using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal class HotelRepository : BaseRepository<Hotel>, IHotelRepository
{
    public HotelRepository(TourAgencyDbContext context) : base(context)
    {
    }
}