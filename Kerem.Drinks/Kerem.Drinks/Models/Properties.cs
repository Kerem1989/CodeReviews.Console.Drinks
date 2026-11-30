using Newtonsoft.Json;

namespace Kerem.Drinks ;

    public class Properties
    {
        [JsonProperty("strDrink")]
        public string? Name { get; set; }
        
    }