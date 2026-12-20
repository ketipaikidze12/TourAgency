using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal class HotelExtraServiceRepository : BaseRepository<HotelExtraService>, IHotelExtraServiceRepository
{
    public HotelExtraServiceRepository(TourAgencyDbContext context) : base(context)
    {
    }
}