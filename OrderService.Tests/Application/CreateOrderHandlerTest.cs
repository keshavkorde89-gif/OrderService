using Microsoft.Extensions.Logging;
using Moq;
using OrderService.Domain.Entities;
using OrderService.Application.Commands;
using OrderService.Application.Handlers;
using OrderService.Application.Interfaces;

namespace OrderService.Tests.UnitTests.Application.Handlers
{
	public class CreateOrderHandlerTests
	{
		private readonly Mock<IOrderRepository> _orderRepositoryMock;
		private readonly Mock<INotificationService> _notificationServiceMock;
		private readonly Mock<IKafkaProducer> _kafkaProducerMock;
		private readonly Mock<ILogger<CreateOrderHandler>> _loggerMock;
		private readonly CreateOrderHandler _createOrderHandler;

		public CreateOrderHandlerTests()
		{
			_orderRepositoryMock = new Mock<IOrderRepository>();
			_notificationServiceMock = new Mock<INotificationService>();
			_kafkaProducerMock = new Mock<IKafkaProducer>();
			_loggerMock = new Mock<ILogger<CreateOrderHandler>>();
			_createOrderHandler = new CreateOrderHandler(
				_orderRepositoryMock.Object,
				_notificationServiceMock.Object,
				_kafkaProducerMock.Object,
				_loggerMock.Object
			);
		}

		[Fact]
		public async Task Handle_ShouldSuccessfullyCreateOrder_AndCallAllDependencies()
		{
			// Arrange
			var customerId = Guid.NewGuid();
			var productId = Guid.NewGuid();
			var createOrderCommand = new CreateOrderCommand(customerId,
											new List<OrderItemDto> { new OrderItemDto(productId, 1) },
											 OrderStatus.Confirmed);

			// Act
			var orderId = await _createOrderHandler.Handle(createOrderCommand, CancellationToken.None);

			// Assert
			Assert.NotEqual(Guid.Empty, orderId);

			_orderRepositoryMock.Verify(repository => repository.AddOrderAsync(It.Is<Order>(order =>
				order.CustomerId == customerId &&
				order.Items.SequenceEqual(createOrderCommand.Items.Select(item => new OrderItem(item.ProductId, item.Quantity))) &&
				order.Status == OrderStatus.Confirmed)), Times.Once);

			_notificationServiceMock.Verify(notificationService => notificationService.NotifyOrderCreated(It.Is<Order>(order =>
				order.CustomerId == customerId &&
				order.Status == OrderStatus.Confirmed), OrderStatus.Confirmed), Times.Once);

			_kafkaProducerMock.Verify(kafkaProducer => kafkaProducer.PublishAsync("Created", It.IsAny<Order>()), Times.Once);
		}
	}
}