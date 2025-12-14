namespace OrderService.Api.RequestModels
{
	public class CreateOrderItemRequest
	{
		public Guid ProductId { get; init; }
		public int Quantity { get; init; }

		public CreateOrderItemRequest(Guid productId, int quantity)
		{
			ProductId = productId;
			Quantity = quantity;
		}
	}
}
