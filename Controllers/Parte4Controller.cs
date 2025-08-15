using Microsoft.AspNetCore.Mvc;
using ProvaPub.Services;

namespace ProvaPub.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class Parte4Controller : ControllerBase
    {
        private readonly CustomerService _customerService;

        public Parte4Controller(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("CanPurchase")]
        public Task<bool> CanPurchase([FromQuery] int customerId, [FromQuery] decimal purchaseValue)
            => _customerService.CanPurchase(customerId, purchaseValue);
    }
}
