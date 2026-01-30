namespace GoServer.modules.session.@interface
{
    public interface IClientSessionService
    {
        public Guid RegisterPlayerSession(IClientSession playerSession);

        public IClientSession? GetByGuid(Guid guid);

        public int GetSessionCount();
    }
}