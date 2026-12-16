using Market.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Sales.Orders.Update
{
    public class UpdateOrderCommandHandler(IAppDbContext db, IAppCurrentUser user) : IRequestHandler<UpdateOrderCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            var query = db.Orders.Where(x => x.Id == request.Id);
            if (!user.IsAdmin)
                query = query.Where(x => x.MarketUserId == user.UserId);

            var order = await query.FirstOrDefaultAsync(cancellationToken) ?? throw new MarketNotFoundException("Narudzba nije pronadjena");

            if (order.Status != Domain.Entities.Sales.OrderStatusType.Draft)
                throw new MarketBusinessRuleException("order.update.notDraft", "Mijenjati se moze narudzba samo u draft statusu");

            var newIds = request.Items.Where(x => !x.Id.HasValue).Select(x => x.ProductId).ToList();
            var products = await db.Products.AsNoTracking().Where(x => newIds.Contains(x.Id) && x.IsEnabled).ToDictionaryAsync(x => x.Id, cancellationToken);

            if (products.Count != newIds.Count)
                throw new MarketBusinessRuleException("order.product.unavailable", "Jedan ili vise proizvoda nisu dostupni");

            var exisingOrderItems = order.Items.ToDictionary(x => x.Id);

            var requestedId = request.Items.Where(x => x.Id.HasValue).Select(x => x.Id!.Value).ToList();
            // delete
            foreach (var item in exisingOrderItems.Values)
            {
                if (!requestedId.Contains(item.Id))
                    db.OrderItems.Remove(item);
            }

            decimal total = 0;
            foreach (var item in request.Items)
            {
                // update item
                if (item.Id.HasValue)
                {
                    var old = exisingOrderItems[item.Id.Value];
                    old.Quantity = item.Quantity;
                    total += old.Quantity * old.UnitPrice;
                }
                // add item
                else
                {
                    var product = products[item.ProductId]; // O(n)
                    var newItem = new OrderItemEntity
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        ProductName = product.Name,
                    };
                    order.Items.Add(newItem);
                    total += newItem.Quantity * newItem.UnitPrice;
                }
            }
            order.Note = request.Note;
            order.TotalAmount = total;
            await db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}