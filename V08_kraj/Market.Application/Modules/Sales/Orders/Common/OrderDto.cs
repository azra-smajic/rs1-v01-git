using Market.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Sales.Orders.Common
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string ReferenceNumber { get; set; }
        public int MarketUserId { get; set; }
        public DateTime OrderedAtUtc { get; set; }
        public OrderStatusType Status { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }
        public int ItemsCount { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }
}