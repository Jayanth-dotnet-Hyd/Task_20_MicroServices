using OrderMicroService.Models;
using static System.Net.WebRequestMethods;

namespace OrderMicroService
{
    public class ProductClient
    {
        private readonly HttpClient _httpClient;
        public ProductClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }



        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/products/{id}");
                if (!response.IsSuccessStatusCode)
                    return null;

                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                return product;
            }
            catch (Exception)
            {
                return null;
            }
        }



    }
}
