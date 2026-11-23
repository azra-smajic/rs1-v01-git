using Market.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Sales.Orders.Create
{
    public class CreateOrderCommandHandler(IAppDbContext db, IAppCurrentUser user) : IRequestHandler<CreateOrderCommand, int>
    {
        public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            int userId = user.UserId ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen");
            var now = DateTime.UtcNow;

            var order = new OrderEntity
            {
                ReferenceNumber = $"ORD-{now:yyyyMMdd}-{Guid.NewGuid()}",
                MarketUserId = userId,
                OrderedAtUtc = now,
                Status = OrderStatusType.Draft,
                TotalAmount = 0,
                Note = request.Note,
            };

            db.Orders.Add(order);
            await db.SaveChangesAsync(cancellationToken);
            return order.Id;
        }
    }
}