using Microsoft.AspNetCore.Mvc;
using ProvaPub.Services;

namespace ProvaPub.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class Parte3Controller : ControllerBase
    {
        private readonly OrderService _orderService;

        public Parte3Controller(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("orders")]
        public async Task<IActionResult> PlaceOrder([FromQuery] string paymentMethod, [FromQuery] decimal paymentValue, [FromQuery] int customerId)
        {
            var order = await _orderService.PayOrder(paymentMethod, paymentValue, customerId);

            var brTz = TryGetBrazilTimeZone();
            var orderDateBr = TimeZoneInfo.ConvertTimeFromUtc(order.OrderDate, brTz);

            return Ok(new
            {
                order.Id,
                order.CustomerId,
                order.Value,
                OrderDateUtc = order.OrderDate,
                OrderDateBr = orderDateBr
            });
        }

        private static TimeZoneInfo TryGetBrazilTimeZone()
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo"); }
            catch { return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"); }
        }
    }
}
