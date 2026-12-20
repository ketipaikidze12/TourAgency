using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.Property(h => h.HotelName).HasMaxLength(100);
        builder.Property(h => h.PricePerDay).HasColumnType("money");
        builder.ToTable(t =>
            t.HasCheckConstraint(
                "CK_Hotel_Rating",
                "[Rating] >= 1 AND [Rating] <= 5"));
    }
}