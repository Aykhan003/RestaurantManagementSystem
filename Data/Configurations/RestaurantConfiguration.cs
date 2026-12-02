using Entity.Common.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Address).IsRequired().HasMaxLength(200);
        builder.Property(r => r.Phone).IsRequired().HasMaxLength(15);
        builder.HasIndex(r => r.Phone).IsUnique();
        builder.Property(r => r.CreatedAt).IsRequired();
        builder.Property(r => r.IsActive).IsRequired();
    }
}
