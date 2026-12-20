using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TourConfiguration : IEntityTypeConfiguration<Tour>
{
    public void Configure(EntityTypeBuilder<Tour> builder)
    {
        builder.Property(t => t.TourName)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(t => t.TourCode)
            .IsRequired();
        
        builder.HasIndex(t => t.TourCode)
            .IsUnique();
        builder.Property(t => t.TotalPrice).HasColumnType("money");
    }
}