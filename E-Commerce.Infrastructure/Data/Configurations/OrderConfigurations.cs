using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Data.Configurations
{
    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(x => x.SubTotal).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);
            builder.OwnsOne(x => x.ShippingAddress, (address) =>
            {
                address.Property(x => x.FirstName).HasMaxLength(50);
                address.Property(x => x.Street).HasMaxLength(180);
                address.Property(x => x.City).HasMaxLength(100);
                address.Property(x => x.Country).HasMaxLength(90);
                
            });
            builder
                .HasMany(x => x.Items)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
