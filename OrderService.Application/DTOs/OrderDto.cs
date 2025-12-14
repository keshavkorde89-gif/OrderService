using OrderService.Domain.Entities;

namespace OrderService.Application.DTOs
{
	public record OrderItemsDto(Guid ProductId, int Quantity);
	public record OrderDto(Guid OrderId, Guid CustomerId, List<OrderItemsDto> Items, DateTimeOffset Timestamp, OrderStatus Status);
}
