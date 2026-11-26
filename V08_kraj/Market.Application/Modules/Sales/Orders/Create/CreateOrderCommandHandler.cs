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
            var ids = request.Items.Select(x => x.ProductId).Distinct().ToList();
            var products = await db.Products.AsNoTracking().Where(x => ids.Contains(x.Id) && x.IsEnabled)
                .ToDictionaryAsync(x => x.Id, cancellationToken);

            if (products.Count != ids.Count)
                throw new MarketBusinessRuleException("order.product.unavailable", "Jedan ili vise proizvoda nisu dostupni");

            var order = new OrderEntity
            {
                ReferenceNumber = $"ORD-{now:yyyyMMdd}-{Guid.NewGuid()}",
                MarketUserId = userId,
                OrderedAtUtc = now,
                Status = OrderStatusType.Draft,
                TotalAmount = 0,
                Note = request.Note,
            };

            foreach (var item in request.Items)
            {
                var product = products[item.ProductId]; // O(n)
                order.Items.Add(new OrderItemEntity
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    ProductName = product.Name,
                });
            }
            order.TotalAmount = order.Items.Sum(x => x.Quantity * x.UnitPrice);
            db.Orders.Add(order);
            await db.SaveChangesAsync(cancellationToken);
            return order.Id;
        }
    }
}