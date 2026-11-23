using Market.Application.Modules.Sales.Orders.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Sales.Orders.GetById
{
    public class GetOrderByIdQueryHandler(IAppDbContext db, IAppCurrentUser user) : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var query = db.Orders.AsNoTracking().Where(x => x.Id == request.Id);
            if (!user.IsAdmin)
                query = query.Where(x => x.MarketUserId == user.UserId);

            return await query.Select(x => new OrderDto
            {
                Id = x.Id,
                ReferenceNumber = x.ReferenceNumber,
                MarketUserId = x.MarketUserId,
                OrderedAtUtc = x.OrderedAtUtc,
                Status = x.Status,
                TotalAmount = x.TotalAmount,
                Note = x.Note,
            }).FirstOrDefaultAsync(cancellationToken) ?? throw new MarketNotFoundException("Narudžba nije pronađena");
        }
    }
}