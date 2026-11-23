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
    }
}