using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TourCityConfiguration : IEntityTypeConfiguration<TourCity>
{
    public void Configure(EntityTypeBuilder<TourCity> builder)
    {
        builder.HasKey(tc => new { tc.TourId, tc.CityId });
        builder.HasOne(tc => tc.Tour).WithMany(t => t.TourCities);
        builder.HasOne(tc => tc.City).WithMany(c => c.TourCities);
        builder.HasIndex(x => new { x.TourId, x.VisitOrder }).IsUnique();
    }
}