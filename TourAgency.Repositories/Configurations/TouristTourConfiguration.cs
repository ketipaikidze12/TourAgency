using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TouristTourConfiguration : IEntityTypeConfiguration<TouristTour>
{
    public void Configure(EntityTypeBuilder<TouristTour> builder)
    {
        builder.HasKey(tt => new {tt.TouristId, tt.TourId});
        
        builder.HasOne(tt => tt.Tourist).WithMany(t => t.TouristTours);
        
        builder.HasOne(tt => tt.Tour).WithMany(t => t.TouristTours);
    }
}