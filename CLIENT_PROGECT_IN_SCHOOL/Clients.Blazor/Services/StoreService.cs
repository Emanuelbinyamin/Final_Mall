using Clients.Model;
using System.Text.Json;
using System.Text;


namespace Clients.Blazor.Services
{
    public class StoreService
    {
        private readonly HttpClient _httpClient;

        public StoreService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        const string URL = "https://localhost:7160/api/Store";


        // #####################################################################################################################################################################
        // #####################################################################################################################################################################
        public async Task<List<Store>?> Read()
        {
            var response = await _httpClient.GetAsync(URL);

            response.EnsureSuccessStatusCode();
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, };

            return JsonSerializer.Deserialize<List<Store>>(jsonString, options);
        }

        // #####################################################################################################################################################################
        public async Task<bool> Update(Store curStore)
        {
            var content = new StringContent(JsonSerializer.Serialize(curStore), Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{URL}/{curStore.Id}", content);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }
            return response.IsSuccessStatusCode;
        }

        // #####################################################################################################################################################################

    }
}
