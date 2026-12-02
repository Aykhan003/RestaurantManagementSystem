using Entity.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(oi => oi.Id);
     
    }
}
