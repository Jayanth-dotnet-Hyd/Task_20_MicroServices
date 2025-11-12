using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductMicroService.Models;

namespace ProductMicroService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private static readonly List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Notebook", Price = 45.0 },
            new Product { Id = 2, Name = "Pen Pack", Price = 10.0 },
            new Product { Id = 3, Name = "Wireless Mouse", Price = 250.0 }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            return Ok(products);
        }
        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            if (p == null)
            {
                return NotFound("Id Not Found");
            }
            return Ok(p);
        }



    }
}
