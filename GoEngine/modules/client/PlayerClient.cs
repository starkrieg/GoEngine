namespace GoEngine.modules
{
    public class PlayerClient : IClient
    {
        private readonly string Name;

        private readonly Guid Id;

        public PlayerClient(Guid Id, string Name)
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