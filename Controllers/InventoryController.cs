
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetInventory()
        {
            var products = new[]
            {
                new { Id = 1, Name = "Laptop", Price = 50000, Stock = 10 },
                new { Id = 2, Name = "Mouse", Price = 500, Stock = 25 },
                new { Id = 3, Name = "Keyboard", Price = 1200, Stock = 15 },
                new { Id = 4, Name = "Monitor", Price = 12000, Stock = 8 }
            };

            return Ok(products);
        }
    }
}
