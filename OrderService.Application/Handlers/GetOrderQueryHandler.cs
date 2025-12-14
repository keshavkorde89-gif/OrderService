using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Application.Queries;
using OrderService.Domain.Entities;

namespace OrderService.Application.Handlers
{
	public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderDto?>
	{
		private readonly IOrderRepository _repo;
		private readonly IMemoryCache _cache;
		private readonly ILogger<GetOrderQueryHandler> _logger;
		private static readonly TimeSpan CacheTTL = TimeSpan.FromMinutes(5);

		public GetOrderQueryHandler(IOrderRepository repo, IMemoryCache cache, ILogger<GetOrderQueryHandler> logger)
		{
			_repo = repo;
			_cache = cache;
			_logger = logger;
		}

		public async Task<OrderDto?> Handle(GetOrderQuery req, CancellationToken ct)
		{
			var cacheKey = GetCacheKey(req.OrderId);
			if (_cache.TryGetValue(cacheKey, out OrderDto? dto) && dto != null)
			{
				_logger.LogInformation("Retrieved order {OrderId} from cache.", req.OrderId);
				return dto;
			}

			var order = await _repo.GetOrderByIdAsync(req.OrderId);
			if (order == null) return null;

			dto = MapToOrderDto(order);
			_cache.Set(cacheKey, dto, CacheTTL);
			_logger.LogInformation("Order {OrderId} has been cached successfully for {CacheDuration} minutes.", req.OrderId, CacheTTL.TotalMinutes);

			return dto;
		}

		private static string GetCacheKey(Guid orderId) => $"order:{orderId}";

		private OrderDto MapToOrderDto(Order order)
		{
			return new OrderDto(
				order.OrderId,
				order.CustomerId,
				order.Items.ConvertAll(i => new OrderItemsDto(i.ProductId, i.Quantity)),
				order.Timestamp,
				order.Status);
		}
	}
}
