using MediatR;

namespace OrderService.Application.Queries
{
	public record GetOrderQuery(Guid OrderId) : IRequest<OrderService.Application.DTOs.OrderDto?>;
}
