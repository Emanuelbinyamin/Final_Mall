using Clients.Model;
using System.Text.Json;
using System.Text;

namespace Clients.Blazor.Services
{
    public class MallService
    {
        private readonly HttpClient _httpClient;

        public MallService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        const string URL = "https://localhost:7160/api/Mall";


        // #####################################################################################################################################################################
        // Create
        public async Task<bool> Create(Mall curMall)
        {
            var content = new StringContent(JsonSerializer.Serialize(curMall),
            Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(URL, content);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }
            return response.IsSuccessStatusCode;
        }

        // #####################################################################################################################################################################
        // Read
        public async Task<List<Mall>?> Read()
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

            return JsonSerializer.Deserialize<List<Mall>>(jsonString, options);
        }

    }
}




