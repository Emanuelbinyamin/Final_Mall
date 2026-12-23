using Clients.Model;
using System.Text.Json;
using System.Text;

namespace Clients.Blazor.Services
{
    public class ClientService
    {
        private readonly HttpClient _httpClient;

        public ClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        const string URL = "https://localhost:7160/api/Clients";

        // #####################################################################################################################################################################
        public async Task<bool> Create(Client curClient)
        {
            var content = new StringContent(JsonSerializer.Serialize(curClient),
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
        public async Task<List<Client>?> Read()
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

            return JsonSerializer.Deserialize<List<Client>>(jsonString, options);
        }

        public async Task<List<Company>> GetAllCompaniesAsync()
        {
            string url = "https://raw.githubusercontent.com/mvila/big-companies/master/data.json";
            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }
            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };

            return JsonSerializer.Deserialize<List<Company>>(jsonString, options);
        }


        public async Task<Client?> GetByEmail(string email)
        {
            var response = await _httpClient.GetAsync($"{URL}/GetByEmail/{email}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
                return null; // Return null if the request failed
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(jsonString))
            {
                return null; // Return null if response is empty
            }

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };

            try
            {
                return JsonSerializer.Deserialize<Client>(jsonString, options);
            }
            catch (JsonException)
            {
                return null; // Return null if deserialization fails
            }
        }
        public async Task<Client?> GetByPassword(string password)
        {
            var response = await _httpClient.GetAsync($"{URL}/GetByPassword/{password}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
                return null; // Return null if the request failed
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(jsonString))
            {
                return null; // Return null if response is empty
            }

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };

            try
            {
                return JsonSerializer.Deserialize<Client>(jsonString, options);
            }
            catch (JsonException)
            {
                return null; // Return null if deserialization fails
            }
        }
        public async Task<Client?> GetByName(string name)
        {
            var response = await _httpClient.GetAsync($"{URL}/GetByName/{name}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
                return null; // Return null if the request failed
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(jsonString))
            {
                return null; // Return null if response is empty
            }

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };

            try
            {
                return JsonSerializer.Deserialize<Client>(jsonString, options);
            }
            catch (JsonException)
            {
                return null; // Return null if deserialization fails
            }
        }

        // #####################################################################################################################################################################
        public async Task<bool> Update(Client curClient)
        {
            var content = new StringContent(JsonSerializer.Serialize(curClient), Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{URL}/{curClient.Id}", content);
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
