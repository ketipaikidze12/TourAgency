using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TouristConfiguration : IEntityTypeConfiguration<Tourist>
{
    public void Configure(EntityTypeBuilder<Tourist> builder)
    {
        builder.Property(t => t.TouristName).HasMaxLength(100);
        builder.Property(t => t.TouristLastName).HasMaxLength(100);
        builder.HasIndex(t => t.PersonalNumber).IsUnique();
        builder.ToTable(t =>
            t.HasCheckConstraint(
                "CK_Tourist_PersonalNumber",
                "LEN(PersonalNumber) = 11"
            ));
    }
}