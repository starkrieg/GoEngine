using GoServer.modules.player.dto;

namespace GoServer.modules.player.@interface
{
    public interface IPlayerService
    {
        public NewPlayerDTO RegisterPlayer(string name);

        public IPlayer? GetByGuid(Guid guid);

        public int GetPlayerCount();
    }
}