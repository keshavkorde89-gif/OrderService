using OrderService.Domain.Entities;

namespace OrderService.Application.Interfaces
{
	public interface IKafkaProducer
	{
		Task PublishAsync(string topic, Order order);
	}
}
