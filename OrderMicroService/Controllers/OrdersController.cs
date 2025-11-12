using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderMicroService.Models;

namespace OrderMicroService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Order> orders = new List<Order>()
        {
            new Order { Id = 1,ProductId = 1,Quantity=2,TotalAmount=30 }
         };

        private static int _nextId = 2;

        private readonly ProductClient _products;

        public OrdersController(IHttpClientFactory httpClientFactory)
        {
            _products = new ProductClient(httpClientFactory.CreateClient("ProductClient"));
        }


   
        

        [HttpGet]
        public IActionResult GetAllOrders() => Ok(orders);

        
        [HttpPost("{productId}/{quantity}")]
        public async Task<IActionResult> CreateOrder(int productId, int quantity)
        {
            

            var product = await _products.GetProductByIdAsync(productId);
            if (product == null) return NotFound("Product not available.");

            

            var total = product.Price * quantity;

            var order = new Order
            {
                Id = _nextId++,
                ProductId = productId,
                Quantity = quantity,
                TotalAmount = total
            };
            orders.Add(order);

            return Ok(order);
        }


    }
}
