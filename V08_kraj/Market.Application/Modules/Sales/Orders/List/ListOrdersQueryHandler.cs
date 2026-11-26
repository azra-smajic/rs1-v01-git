using Market.Application.Modules.Catalog.Products.Queries.List;
using Market.Application.Modules.Sales.Orders.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Sales.Orders.List
{
    public class ListOrdersQueryHandler(IAppDbContext db, IAppCurrentUser user) : IRequestHandler<ListOrdersQuery, PageResult<OrderDto>>
    {
        public async Task<PageResult<OrderDto>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
        {
            var query = db.Orders.AsNoTracking();
            if (!user.IsAdmin)
                query = query.Where(x => x.MarketUserId == user.UserId);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();
                query = query.Where(x => x.ReferenceNumber.ToLower().Contains(search));
            }
            if (request.Status.HasValue)
                query = query.Where(x => x.Status == request.Status.Value);

            var projected = query.OrderByDescending(x => x.OrderedAtUtc).ThenByDescending(x => x.Id).
                Select(x => new OrderDto
                {
                    Id = x.Id,
                    ReferenceNumber = x.ReferenceNumber,
                    MarketUserId = x.MarketUserId,
                    OrderedAtUtc = x.OrderedAtUtc,
                    Status = x.Status,
                    TotalAmount = x.TotalAmount,
                    Note = x.Note,
                    ItemsCount = x.Items.Count,
                    Items = x.Items.OrderBy(i => i.Id).Select(i => new OrderItemDto
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        LineTotal = i.Quantity * i.UnitPrice
                    }).ToList(),
                });

            return await PageResult<OrderDto>.FromQueryableAsync(projected, request.Paging, cancellationToken);
        }
    }
}