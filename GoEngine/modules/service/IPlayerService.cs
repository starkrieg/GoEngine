using System.Collections.Concurrent;
using GoEngine.modules;
using GoEngine.modules.game;

namespace GoEngine;

public interface IPlayerService
{
    public NewPlayerDTO RegisterPlayer(string name);

    public IClient? GetByGuid(Guid guid);

    public int GetPlayerCount();
}