using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using OrderService.Application.DTOs;
using OrderService.Application.Handlers;
using OrderService.Application.Interfaces;
using OrderService.Application.Queries;
using OrderService.Domain.Entities;

public class GetOrderQueryHandlerTests
{
	private readonly Mock<IOrderRepository> _mockRepo;
	private readonly IMemoryCache _cache;
	private readonly ILogger<GetOrderQueryHandler> _logger;
	private readonly GetOrderQueryHandler _handler;

	public GetOrderQueryHandlerTests()
	{
		_mockRepo = new Mock<IOrderRepository>();
		_cache = new MemoryCache(new MemoryCacheOptions());
		_logger = new Mock<ILogger<GetOrderQueryHandler>>().Object;
		_handler = new GetOrderQueryHandler(_mockRepo.Object, _cache, _logger);
	}

	[Fact]
	public async Task Handle_ShouldReturnCachedOrder_WhenOrderIsInCache()
	{
		// Arrange
		var orderId = Guid.NewGuid();
		var cachedOrderDto = new OrderDto(orderId, Guid.NewGuid(), new List<OrderItemsDto>(), DateTime.UtcNow, OrderStatus.Pending);
		var cacheKey = $"order:{orderId}";
		_cache.Set(cacheKey, cachedOrderDto);
		var query = new GetOrderQuery(orderId);

		// Act
		var result = await _handler.Handle(query, CancellationToken.None);

		// Assert
		Assert.Equal(cachedOrderDto, result);
	}

	[Fact]
	public async Task Handle_ShouldReturnNull_WhenOrderDoesNotExist()
	{
		// Arrange
		var orderId = Guid.NewGuid();
		var query = new GetOrderQuery(orderId);

		// Act
		var result = await _handler.Handle(query, CancellationToken.None);

		// Assert
		Assert.Null(result);
	}
}
