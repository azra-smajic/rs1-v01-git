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

            order.Note = request.Note;
            await db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}