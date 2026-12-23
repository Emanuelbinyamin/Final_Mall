using Clients.Model;
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Globalization;

namespace Clients.Blazor.Services
{
    public class OrderService
    {
        const string URL = "https://localhost:7160/api/Order";

        private readonly HttpClient _httpClient;

        public OrderService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public List<Order> Filter(List<Order> list, int year, int month)
        {
            //מחזירה את אוסף ההזמנות לשנה וחודש, אם השנה היא מינוס 1 אז מחזירה עבור כל השנים.
            List<Order> filterdList = new List<Order>();
            foreach (Order item in list)
                if ((year == -1 || item.Date.Year == year) && item.Date.Month == month)
                    filterdList.Add(item);
            return filterdList;
        }
        public Dictionary<string, int> ToDictionary(List<Order> list, int year)
        {
            // מחזירה משתנה מסוג מילון הכולל עבור כל חודש בשנה מסוימת את כמות ההזמנות לאותו חודש .
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            for (int i = 1; i <= 12; i++)
            {
                // מציאת שם החודש 
                string monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(i);
                dictionary.Add(monthName, Filter(list, year, i).Count);
            }
            return dictionary;
        }
        public int GetMonthNumber(string monthName)
        {
            // המרת שם חודש למספרו - לפי מיקומו - לטובת המיון
            return DateTime.ParseExact(monthName, "MMMM", CultureInfo.CurrentCulture).Month;
        }
        // #####################################################################################################################################################################
        // #####################################################################################################################################################################

        public async Task<bool> Create(Order curOrder)
        {
            var content = new StringContent(JsonSerializer.Serialize(curOrder),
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

        public async Task<List<Order>?> Read()
        {
            var response = await _httpClient.GetAsync(URL);
            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };

            return JsonSerializer.Deserialize<List<Order>>(jsonString, options);
        }


        // #####################################################################################################################################################################
        // #####################################################################################################################################################################

        public async Task<bool> Update(Order curOrder)
        {
            var content = new StringContent(JsonSerializer.Serialize(curOrder),
            Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{URL}/{curOrder.Id}", content);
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

        // #####################################################################################################################################################################
        // #####################################################################################################################################################################



    }
}
