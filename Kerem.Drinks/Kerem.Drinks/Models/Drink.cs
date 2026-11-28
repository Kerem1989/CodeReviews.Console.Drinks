
using System.Net;
using Newtonsoft.Json;

namespace Kerem.Drinks ;

public class Drink
{
    [JsonProperty("drinks")]
    public List<Properties>? Properties { get; set; }

}