using System.Text.Json.Serialization;

namespace BlazzorDbzPersonagem.Data
{

    public class Personagem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("originPlanet")]
        public Planeta OriginPlanet { get; set; }

        [JsonPropertyName("transformations")]
        public List<Transformacao> Transformations { get; set; }
    }

 
    public class Planeta
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

   
    public class Transformacao
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}