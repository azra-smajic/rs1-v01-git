using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Domain.Entities.Sales
{
    public enum OrderStatusType
    {
        Draft = 1,
        Confirmed = 2,
        Paid = 3,
        Completed = 4,
        Cancelled = 5,
    }
}