namespace GoEngine
{
    public record PlayerDTO(IPlayerSession PlayerSession)
    {
        readonly string name = PlayerSession.GetPlayerName();
    }
}