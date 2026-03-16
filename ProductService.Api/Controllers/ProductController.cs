using Microsoft.AspNetCore.Mvc;
using ProductService;

namespace ProductService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        static List<Product> products = new List<Product>()
        {
            new Product{ Id = 1, Name = "Laptop", Price = 1000 },
            new Product{ Id = 2, Name = "Phone", Price = 500 }
        };

        [HttpGet]
        public IEnumerable<Product> Get()
        {
            return products;
        }
    }
}