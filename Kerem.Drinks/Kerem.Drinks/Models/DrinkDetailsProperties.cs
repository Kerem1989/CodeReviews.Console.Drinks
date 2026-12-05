using Newtonsoft.Json;

namespace Kerem.Drinks.Models ;

    public class DrinkDetailsProperties
    {
        [JsonProperty("strCategory")]
        public string? Category { get; set; }
        [JsonProperty("strDrink")]
        public string? Name { get; set; }
        [JsonProperty("strGlass")]
        public string? Glass { get; set; }
    }