using Microsoft.Extensions.Logging;
using OrderService.Application.Interfaces;
using OrderService.Domain.Entities;
using Polly;
using Polly.Retry;
using System.Net.Http.Json;

namespace OrderService.Infrastructure.Services
{
	public class NotificationService : INotificationService
	{
		private readonly IHttpClientFactory _httpFactory;
		private readonly ILogger<NotificationService> _logger;

		private readonly AsyncRetryPolicy<HttpResponseMessage> _pendingPolicy;
		private readonly AsyncRetryPolicy<HttpResponseMessage> _confirmedPolicy;
		private readonly AsyncRetryPolicy<HttpResponseMessage> _shippedPolicy;

		public NotificationService(IHttpClientFactory httpFactory, ILogger<NotificationService> logger)
		{
			_httpFactory = httpFactory;
			_logger = logger;

			_pendingPolicy = Policy.HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
								  .WaitAndRetryAsync(3, retry => TimeSpan.FromSeconds(Math.Pow(2, retry)));

			_confirmedPolicy = Policy.HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
								  .WaitAndRetryAsync(5, retry => TimeSpan.FromSeconds(Math.Pow(2, retry)));

			_shippedPolicy = Policy.HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
								  .WaitAndRetryAsync(2, retry => TimeSpan.FromSeconds(Math.Pow(2, retry)));
		}

		public async Task NotifyOrderCreated(Order order, OrderStatus status)
		{
			if (status == OrderStatus.Cancelled) return;

			var client = _httpFactory.CreateClient("notification");
			var payload = CreatePayload(order, status);

			if (status == OrderStatus.Shipped)
			{
				await Task.Delay(TimeSpan.FromSeconds(5));
			}

			var policy = GetRetryPolicy(status);
			_logger.LogInformation("Calling NotificationService for OrderId:{OrderId} with status {Status}", order.OrderId, status);

			var response = await policy.ExecuteAsync(() => client.PostAsJsonAsync("notifications/order", payload));

			LogResponse(response, order.OrderId);
		}

		private object CreatePayload(Order order, OrderStatus status)
		{
			return new
			{
				order.OrderId,
				order.CustomerId,
				Items = order.Items.Select(i => new { i.ProductId, i.Quantity }),
				order.Timestamp,
				Status = status.ToString()
			};
		}

		private AsyncRetryPolicy<HttpResponseMessage> GetRetryPolicy(OrderStatus status)
		{
			return status switch
			{
				OrderStatus.Pending => _pendingPolicy,
				OrderStatus.Confirmed => _confirmedPolicy,
				OrderStatus.Shipped => _shippedPolicy,
				_ => _pendingPolicy
			};
		}

		private void LogResponse(HttpResponseMessage response, Guid orderId)
		{
			if (!response.IsSuccessStatusCode)
			{
				_logger.LogError("NotificationService returned {StatusCode} for OrderId:{OrderId}", response.StatusCode, orderId);
			}
			else
			{
				_logger.LogInformation("NotificationService acknowledged order {OrderId}", orderId);
			}
		}

	}
}
