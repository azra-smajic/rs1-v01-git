using Market.Application.Modules.Sales.Orders.Common;
using Market.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Sales.Orders.List
{
    public class ListOrdersQuery : BasePagedQuery<OrderDto>
    {
        public string? Search { get; set; }
        public OrderStatusType? Status { get; set; }
    }
}