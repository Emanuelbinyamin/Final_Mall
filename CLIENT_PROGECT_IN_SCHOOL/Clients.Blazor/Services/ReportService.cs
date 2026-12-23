using Clients.Model;
using System.Text.Json;
using System.Text;

namespace Clients.Blazor.Services
{
    public class ReportService
    {
        const string URL = "https://localhost:7160/api/Report";

        private readonly HttpClient _httpClient;

        public ReportService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // #####################################################################################################################################################################
        // #####################################################################################################################################################################

        public async Task<bool> Create(Report curReport)
        {
            var content = new StringContent(JsonSerializer.Serialize(curReport),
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
        // #####################################################################################################################################################################

        public async Task<List<Report>?> Read()
        {
            var response = await _httpClient.GetAsync(URL);
            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };

            return JsonSerializer.Deserialize<List<Report>>(jsonString, options);
        }


        // #####################################################################################################################################################################
        // #####################################################################################################################################################################

        public async Task<bool> Update(Report curReport)
        {
            var content = new StringContent(JsonSerializer.Serialize(curReport),
            Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{URL}/{curReport.Id}", content);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }
            return response.IsSuccessStatusCode;
        }

        // #####################################################################################################################################################################
        // #####################################################################################################################################################################

        public async Task<bool> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync($"{URL}/{id}");
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }
            return response.IsSuccessStatusCode;
        }

    }
}
