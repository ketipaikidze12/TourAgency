using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal class ExtraServiceRepository : BaseRepository<ExtraService>, IExtraServiceRepository
{
    public ExtraServiceRepository(TourAgencyDbContext context) : base(context)
    {
    }
}