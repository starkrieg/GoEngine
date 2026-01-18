using System.Collections.Concurrent;
using GoEngine.modules;
using GoEngine.modules.game;

namespace GoEngine;

public interface IPlayerSessionService
{
    public Guid RegisterPlayerSession(IPlayerSession playerSession);

    public IPlayerSession? GetByGuid(Guid guid);

    public int GetSessionCount();
}