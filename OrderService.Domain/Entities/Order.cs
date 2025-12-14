namespace OrderService.Domain.Entities;

public class Order
{
	public Guid OrderId { get; init; } = Guid.NewGuid();
	public Guid CustomerId { get; init; }
	public List<OrderItem> Items { get; init; } = new();
	public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
	public OrderStatus Status { get; private set; } = OrderStatus.Pending;

	public void SetStatus(OrderStatus status)
	{
		Status = status;
	}

	public int TotalQuantity() => Items.Sum(i => i.Quantity);

}

