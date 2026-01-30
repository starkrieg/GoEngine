using System.Text.Json.Serialization;

namespace GoServer.modules.player.dto
{
    public record NewPlayerDTO(Guid id, string name)
    {   
        public Guid id { get; set; } = id;
        
        public string name { get; set; } = name;
    }
}