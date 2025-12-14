using Microsoft.AspNetCore.Mvc;

namespace OrderService.Api.Controllers
{
	[ApiController]
	[Route("notifications")]
	public class NotificationController : ControllerBase
	{
		private readonly ILogger<NotificationController> _logger;

		public NotificationController(ILogger<NotificationController> logger)
		{
			_logger = logger;
		}

		[HttpPost("order")]
		public IActionResult Receive([FromBody] object payload)
		{
			_logger.LogInformation("Received order notification: {@Payload}", payload);
			return Ok(new { received = true });
		}
	}
}
