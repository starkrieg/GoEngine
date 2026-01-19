using GoEngine.modules.player.dto;

namespace GoEngine.modules.player.@interface
{
    public interface IPlayerService
    {
        public NewPlayerDTO RegisterPlayer(string name);

        public IPlayer? GetByGuid(Guid guid);

        public int GetPlayerCount();
    }
}