using Microsoft.AspNetCore.Mvc;

namespace ProductsApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ILogger<ProductsController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetProducts")]
        public List<Products> Get()
        {
            return new List<Products>()
            {
                new Products
                {
                    Name = "Rice",
                    Price = 6.49m,
                    CreatedAt = DateTime.Now
                },
                new Products
                {
                    Name = "Potatos",
                    Price = 7.99m,
                    CreatedAt = DateTime.Now
                },
                new Products
                {
                    Name = "Beans",
                    Price = 4.99m,
                    CreatedAt = DateTime.Now
                },
            };
        }
    }
}
