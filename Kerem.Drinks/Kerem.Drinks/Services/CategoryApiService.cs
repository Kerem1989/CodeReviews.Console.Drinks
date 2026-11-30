using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace Kerem.Drinks ;

    public class CategoryApiService
    {
        private readonly  HttpClient _httpClient;
        public CategoryApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task CategoryApiCall()
        {
            _httpClient.BaseAddress = new Uri("https://www.thecocktaildb.com/api/json/v1/1/list.php?c=list");
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            var json = await _httpClient.GetStringAsync(
                _httpClient.BaseAddress);
            var resultList = JsonConvert.DeserializeObject<Category>(json);
            int num = 1;
            foreach (var category in resultList.Categories)
            {
                Console.WriteLine($"{num} {category.StrCategory}");
                num++;
            }
        }
    }