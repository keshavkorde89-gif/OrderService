using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using OrderService.Api.Controllers;
using OrderService.Api.RequestModels;
using OrderService.Application.Commands;
using OrderService.Application.DTOs;
using OrderService.Application.Queries;
using OrderService.Domain.Entities;

namespace OrderService.Tests.Api
{
	public class OrdersControllerTests
	{
		private readonly Mock<IMediator> _mediatorMock;
		private readonly OrdersController _controller;

		public OrdersControllerTests()
		{
			_mediatorMock = new Mock<IMediator>();
			_controller = new OrdersController(_mediatorMock.Object);
		}

		[Fact]
		public async Task Create_ReturnsCreatedAtActionResult_WhenRequestIsValid()
		{
			// Arrange
			var request = CreateValidOrderRequest();
			var orderId = Guid.NewGuid();
			_mediatorMock.Setup(m => m.Send(It.IsAny<CreateOrderCommand>(), default))
				.ReturnsAsync(orderId);

			// Act
			var result = await _controller.Create(request);

			// Assert
			var actionResult = Assert.IsType<CreatedAtActionResult>(result);
			Assert.Equal(orderId, actionResult.RouteValues["id"]);
		}

		[Fact]
		public async Task Create_ReturnsBadRequest_WhenRequestIsNull()
		{
			// Act
			var result = await _controller.Create(null);

			// Assert
			Assert.IsType<BadRequestObjectResult>(result);
		}

		[Fact]
		public async Task Get_ReturnsOkResult_WhenOrderExists()
		{
			// Arrange
			var orderId = Guid.NewGuid();
			var orderDto = CreateOrderDto(orderId);
			_mediatorMock.Setup(m => m.Send(It.IsAny<GetOrderQuery>(), default))
				.ReturnsAsync(orderDto);

			// Act
			var result = await _controller.Get(orderId);

			// Assert
			var actionResult = Assert.IsType<OkObjectResult>(result);
			Assert.Equal(orderDto, actionResult.Value);
		}

		[Fact]
		public async Task Get_ReturnsNotFound_WhenOrderDoesNotExist()
		{
			// Arrange
			var orderId = Guid.NewGuid();
			_mediatorMock.Setup(m => m.Send(It.IsAny<GetOrderQuery>(), default))
				.ReturnsAsync((OrderDto)null);

			// Act
			var result = await _controller.Get(orderId);

			// Assert
			Assert.IsType<NotFoundResult>(result);
		}

		private CreateOrderRequest CreateValidOrderRequest()
		{
			return new CreateOrderRequest(
				Guid.NewGuid(),
				new List<CreateOrderItemRequest>
				{
						new CreateOrderItemRequest(Guid.NewGuid(), 1)
				},
				OrderStatus.Pending);
		}

		private OrderDto CreateOrderDto(Guid orderId)
		{
			return new OrderDto(orderId, Guid.NewGuid(), new List<OrderItemsDto>(), DateTime.UtcNow, OrderStatus.Pending);
		}
	}
}
