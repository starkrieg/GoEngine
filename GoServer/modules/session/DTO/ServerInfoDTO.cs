namespace GoServer.modules.session.dto
{
    public record ServerInfoDTO(int playerCount, int playerOnlineCount, int gameSessionCount)
    {
        readonly int playerCount = playerCount;

        readonly int playerOnlineCount = playerOnlineCount;

        readonly int gameSessionCount = gameSessionCount;
    }
}