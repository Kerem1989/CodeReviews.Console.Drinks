using System.Text.Json.Serialization;

namespace Kerem.Drinks ;

    public class CategoriesProperties
    {
        [JsonPropertyName("strCategory")] 
        public string StrCategory { get; set; }
    }