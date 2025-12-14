
using MediatR;
using Microsoft.Extensions.Logging;
using OrderService.Application.Commands;
using OrderService.Application.Interfaces;
using OrderService.Domain.Entities;

namespace OrderService.Application.Handlers
{
	public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
	{
		private readonly IOrderRepository _repo;
		private readonly INotificationService _notificationClient;
		private readonly IKafkaProducer _kafkaProducer;
		private readonly ILogger<CreateOrderHandler> _logger;

		public CreateOrderHandler(IOrderRepository repo, INotificationService notificationClient, IKafkaProducer kafkaProducer, ILogger<CreateOrderHandler> logger)
		{
			_repo = repo;
			_notificationClient = notificationClient;
			_kafkaProducer = kafkaProducer;
			_logger = logger;
		}

		public async Task<Guid> Handle(CreateOrderCommand req, CancellationToken ct)
		{
			var order = CreateOrder(req);
			await _repo.AddOrderAsync(order);

			LogOrderCreation(order, req.Status);

			if (order.Status == OrderStatus.Cancelled)
			{
				LogOrderCancellation(order);
				return order.OrderId;
			}

			if (order.Status == OrderStatus.Confirmed && order.TotalQuantity() > 10)
			{
				LogPotentialFraud(order);
			}

			await NotifyOrderCreated(order);
			await PublishOrderCreatedEvent(order);

			return order.OrderId;
		}

		private Order CreateOrder(CreateOrderCommand req)
		{
			var orderItems = req.Items.Select(i => new OrderItem(i.ProductId, i.Quantity)).ToList();

			var order = new Order
			{
				CustomerId = req.CustomerId,
				Items = orderItems
			};
			order.SetStatus(req.Status);
			return order;
		}

		private void LogOrderCreation(Order order, OrderStatus status)
		{
			var auditTag = status.ToString().ToUpper() + "_FLOW";
			_logger.LogInformation("Order created {OrderId} AuditTag:{AuditTag}", order.OrderId, auditTag);
		}

		private void LogOrderCancellation(Order order)
		{
			_logger.LogInformation("Order {OrderId} cancelled — no notifications or events.", order.OrderId);
		}

		private void LogPotentialFraud(Order order)
		{
			_logger.LogWarning("Potential fraud detected: High-volume confirmed order. OrderId:{OrderId}", order.OrderId);
		}

		private async Task NotifyOrderCreated(Order order)
		{
			await _notificationClient.NotifyOrderCreated(order, order.Status);
		}

		private async Task PublishOrderCreatedEvent(Order order)
		{
			string eventMessage = CreateOrderEventMessage(order);
			_logger.LogInformation(eventMessage);
			await _kafkaProducer.PublishAsync("orders.created", order);
		}
		private string CreateOrderEventMessage(Order order)
		{
			return $"Order Created: {order.OrderId}, Customer: {order.CustomerId}, Status: {order.Status}";
		 }

	}
}
