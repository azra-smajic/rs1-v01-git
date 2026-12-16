using Market.Application.Modules.Sales.Orders.Common;
using Market.Application.Modules.Sales.Orders.Create;
using Market.Application.Modules.Sales.Orders.Delete;
using Market.Application.Modules.Sales.Orders.GetById;
using Market.Application.Modules.Sales.Orders.List;
using Market.Application.Modules.Sales.Orders.Update;
using Microsoft.AspNetCore.Mvc;

namespace Market.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public sealed class OrdersController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateOrderCommand command, CancellationToken ct)
        {
            int id = await sender.Send(command, ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpGet("{id:int}")]
        public Task<OrderDto> GetById(int id, CancellationToken ct)
            => sender.Send(new GetOrderByIdQuery { Id = id }, ct);

        [HttpGet]
        public Task<PageResult<OrderDto>> List([FromQuery] ListOrdersQuery query, CancellationToken ct)
            => sender.Send(query, ct);

        [HttpPut("{id:int}")]
        public async Task Update(int id, UpdateOrderCommand command, CancellationToken ct)
        {
            command.Id = id;
            await sender.Send(command, ct);
        }

        [HttpDelete("{id:int}")]
        public async Task Delete(int id, CancellationToken ct)
        {
            await sender.Send(new DeleteOrderCommand { Id = id }, ct);
        }
    }
}