using GoServer.modules.player.@interface;

namespace GoServer.modules.player.dto
{
    public record PlayerDTO(IPlayer Player)
    {
        readonly string name = Player.GetName();
    }
}