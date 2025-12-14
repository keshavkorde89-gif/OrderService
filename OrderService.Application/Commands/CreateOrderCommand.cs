using MediatR;
using OrderService.Domain.Entities;

namespace OrderService.Application.Commands
{
	public record CreateOrderCommand(Guid CustomerId, List<OrderItemDto> Items, OrderStatus Status) : IRequest<Guid>;

	public record OrderItemDto(Guid ProductId, int Quantity);

}
