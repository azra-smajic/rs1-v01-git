using Market.Domain.Common;
using Market.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Domain.Entities.Sales
{
    public class OrderEntity : BaseEntity
    {
        public string ReferenceNumber { get; set; }
        public int MarketUserId { get; set; }
        public MarketUserEntity? MarketUser { get; set; }
        public DateTime OrderedAtUtc { get; set; }
        public DateTime? PaidAtUtc { get; set; }
        public OrderStatusType Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }
        public ICollection<OrderItemEntity> Items { get; set; } = new List<OrderItemEntity>();

        public static class Constraints
        {
            public const int ReferenceMaxLength = 50;
        }
    }
}