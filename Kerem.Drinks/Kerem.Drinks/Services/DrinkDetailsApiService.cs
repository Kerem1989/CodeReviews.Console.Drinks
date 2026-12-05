using System.Net.Http.Headers;
using Kerem.Drinks.Models;
using Newtonsoft.Json;
using Spectre.Console;

namespace Kerem.Drinks.Services ;

    public class DrinkDetailsApiService
    {
        private readonly HttpClient _httpClient;

        public DrinkDetailsApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task GetDrinkDetailsAsync(string name)
        {
            _httpClient.BaseAddress = new Uri($"https://www.thecocktaildb.com/api/json/v1/1/search.php?s={name}");
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            try
            {
                var json = await _httpClient.GetStringAsync(_httpClient.BaseAddress);
                var resultList = JsonConvert.DeserializeObject<DrinkDetails>(json);
                if (resultList.DrinkDetailsProperties != null)
                {
                    foreach (var property in resultList.DrinkDetailsProperties)
                    {
                        Console.WriteLine(
                            $"This one is called {property.Name}, you would categorize it as a {property.Category} and use a {property
                                .Glass} to enjoy it");
                        Console.WriteLine(" ");
                    }
                }
                else
                {
                    AnsiConsole.MarkupLine("[red]There are no results for this category.[/]");
                }
            }
            catch (HttpRequestException e)
            {
                AnsiConsole.WriteException(e);
            }
        }
    }