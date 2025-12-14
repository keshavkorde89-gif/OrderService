using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OrderService.Application.Interfaces;
using StackExchange.Redis;

namespace OrderService.Infrastructure.Repositories
{
	public class OrderRepository : IOrderRepository
	{
		private readonly AppDbContext _context;
		private readonly IDatabase _cache;
		private readonly ILogger<OrderRepository> _logger;
		public OrderRepository(AppDbContext context, IConnectionMultiplexer redis, ILogger<OrderRepository> logger)
		{
			_context = context;
			_cache = redis.GetDatabase();
			_logger = logger;
		}

		public async Task AddOrderAsync(Domain.Entities.Order order)
		{
			try
			{
				_context.Orders.Add(order);
				await _context.SaveChangesAsync();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);
				throw;
			}
		}

		public async Task<Domain.Entities.Order> GetOrderByIdAsync(Guid id)
		{
			var cached = await _cache.StringGetAsync(id.ToString());
			if (cached.HasValue)
			{
				var orderJson = cached.ToString();
				return JsonConvert.DeserializeObject<Domain.Entities.Order>(orderJson) ?? 
					throw new InvalidOperationException("Deserialization returned null.");
			}

			var order = await _context.Orders.FindAsync(id);
			if (order != null)
				await _cache.StringSetAsync(id.ToString(), JsonConvert.SerializeObject(order), TimeSpan.FromMinutes(5));

			return order ?? throw new InvalidOperationException("Order not found.");
		}
	}
}
