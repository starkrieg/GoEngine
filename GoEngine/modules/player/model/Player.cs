using GoEngine.modules.player.@interface;

namespace GoEngine.modules.player.model
{
    public class Player : IPlayer
    {
        private readonly string Name;

        private readonly Guid Id;

        public Player(Guid Id, string Name)
        {
            this.Id = Id;
            this.Name = Name;
        }

        public Guid GetGuid()
        {
            return this.Id;
        }

        public string GetName()
        {
            return this.Name;
        }
    }
}