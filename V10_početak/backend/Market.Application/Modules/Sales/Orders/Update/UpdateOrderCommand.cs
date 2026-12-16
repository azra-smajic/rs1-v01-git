using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Sales.Orders.Update
{
    public class UpdateOrderCommand : IRequest<Unit>
    {
        [JsonIgnore]
        public int Id { get; set; }

        public string? Note { get; set; }
        public List<UpdateOrderItemRequest> Items { get; set; }
    }

    public class UpdateOrderItemRequest
    {
        public int? Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}