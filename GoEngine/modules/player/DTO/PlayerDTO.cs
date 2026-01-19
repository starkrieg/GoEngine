using GoEngine.modules.player.@interface;

namespace GoEngine.modules.player.dto
{
    public record PlayerDTO(IPlayer Player)
    {
        readonly string name = Player.GetName();
    }
}