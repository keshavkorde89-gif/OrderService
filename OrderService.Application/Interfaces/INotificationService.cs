using OrderService.Domain.Entities;

namespace OrderService.Application.Interfaces
{
	public interface INotificationService
	{
		Task NotifyOrderCreated(Order order, OrderStatus status);
	}
}
