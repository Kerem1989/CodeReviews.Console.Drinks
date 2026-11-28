using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace Kerem.Drinks ;

    public class Category
    {
        [JsonProperty("drinks")]
        public List<CategoriesProperties>? Categories { get; set; }
    }