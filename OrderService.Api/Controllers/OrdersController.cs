using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.Api.RequestModels;
using OrderService.Application.Commands;
using OrderService.Application.Queries;

namespace OrderService.Api.Controllers
{
    [ApiController]
	[Route("orders")]
	public class OrdersController : ControllerBase
	{
		private readonly IMediator _mediator;
		public OrdersController(IMediator mediator) => _mediator = mediator;

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CreateOrderRequest req)
		{
			if (req == null)
			{
				return BadRequest("Request cannot be null.");
			}

			var orderItems = req.Items?
				.Select(i => new OrderItemDto(i.ProductId, i.Quantity))
				.ToList() ?? new List<OrderItemDto>();

			var cmd = new CreateOrderCommand(req.CustomerId, orderItems, req.Status);
			var id = await _mediator.Send(cmd);

			return CreatedAtAction(nameof(Get), new { id }, new { id });
		}

		[HttpGet("{id:guid}")]
		public async Task<IActionResult> Get(Guid id)
		{
			var query = new GetOrderQuery(id);
			var dto = await _mediator.Send(query);
			return dto == null ? NotFound() : Ok(dto);
		}
	}
	
}
