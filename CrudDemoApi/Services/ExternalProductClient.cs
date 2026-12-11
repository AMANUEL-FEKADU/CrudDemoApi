using CrudDemoApi.Models;
using System.Net.Http.Json;

namespace CrudDemoApi.Services
{
    public class ExternalProductClient
    {
        private readonly HttpClient _httpClient;

        public ExternalProductClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Product?> GetExternalProductAsync(int id)
        {
            var res = await _httpClient.GetAsync($"posts/{id}");

            if (!res.IsSuccessStatusCode)
            {
                return null;
            }
            return await res.Content.ReadFromJsonAsync<Product>();
        }

        public async Task<Product?>  SendProductAsync(CreateProductRequest request)
        {
            var res = await _httpClient.PostAsJsonAsync("api/external-product", request);

            if (!res.IsSuccessStatusCode)
            {
                return null;
            }
            return await res.Content.ReadFromJsonAsync<Product>();
        }

        public async Task<ExternalPostDto?> GetExternalPostAsync(int id)
        {
            var res = await _httpClient.GetAsync($"posts/{id}");

            if (!res.IsSuccessStatusCode)
            {
                return null;
            }

            return await res.Content.ReadFromJsonAsync<ExternalPostDto>();
        }

    }
}
