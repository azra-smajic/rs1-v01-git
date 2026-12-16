using Market.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Infrastructure.Database.Configurations.Sales
{
    public class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
    {
        public void Configure(EntityTypeBuilder<OrderEntity> builder)
        {
            builder.ToTable("Orders");

            builder.Property(x => x.ReferenceNumber).HasMaxLength(OrderEntity.Constraints.ReferenceMaxLength);

            builder.HasOne(x => x.MarketUser).WithMany().HasForeignKey(x => x.MarketUserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}