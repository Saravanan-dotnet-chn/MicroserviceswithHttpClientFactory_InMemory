using System.Net.Http.Json;
using ProductDto = OrderService.Clients.ProductDto;

namespace OrderService.Clients
{
    public class ProductApiClient
    {
        private readonly HttpClient _client;
        private readonly ILogger<ProductApiClient> _logger;

        public ProductApiClient(HttpClient client, ILogger<ProductApiClient> logger)
        {
            _client = client;
            _logger = logger;
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            try
            {
                var response = await _client.GetAsync($"api/products/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("ProductService returned {Status} for id {Id}", response.StatusCode, id);
                    return null;
                }

                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                return product;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error calling ProductService");
                return null;
            }
        }
    }

    // Local DTO to match ProductService model
    public class ProductDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Price { get; set; }
    }
}
