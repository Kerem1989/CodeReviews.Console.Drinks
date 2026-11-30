using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace Kerem.Drinks ;

    public class DrinkByCategoryApiService
    {
        private readonly HttpClient _httpClient;
        public DrinkByCategoryApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task GetDrinkAsync(string name)
        {
            _httpClient.BaseAddress = new Uri($"https://www.thecocktaildb.com/api/json/v1/1/filter.php?c={name}");
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            var json = await _httpClient.GetStringAsync(
                _httpClient.BaseAddress);
            var resultList = JsonConvert.DeserializeObject<Drink>(json);
            int num = 1;
            foreach (var property in resultList.Properties)
            {
                Console.WriteLine($"{num}: {property.Name}");
                num++;
            }

        }
    }