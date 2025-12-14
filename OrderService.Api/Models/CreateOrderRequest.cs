using OrderService.Domain.Entities;

namespace OrderService.Api.RequestModels
{
    public class CreateOrderRequest
	{
		public Guid CustomerId { get; set; }
		public List<CreateOrderItemRequest> Items { get; set; } = new();
		public OrderStatus Status { get; set; } = OrderStatus.Pending;

		public CreateOrderRequest(Guid customerId, List<CreateOrderItemRequest> items, OrderStatus status = OrderStatus.Pending)
		{
			CustomerId = customerId;
			Items = items ?? new List<CreateOrderItemRequest>();
			Status = status;
		}
	}
}
