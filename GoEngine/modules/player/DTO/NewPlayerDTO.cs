namespace GoEngine.modules.player.dto
{
    public record NewPlayerDTO(Guid id, string name)
    {
        readonly Guid id = id;

        readonly string name = name;
    }
}