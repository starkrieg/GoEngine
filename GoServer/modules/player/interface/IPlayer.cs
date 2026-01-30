using GoServer.modules.client.@interface;

namespace GoServer.modules.player.@interface
{
    public interface IPlayer : IClient
    {
        // this interface is so the player services can be bound to this specific interface, and not the IClient
        // this is to better abstract the Player implementation from overall clients
    }
}