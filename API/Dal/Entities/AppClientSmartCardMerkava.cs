namespace API.Dal.Entities
{
    public partial class AppClientSmartCardMerkava
    {
        public int ClientSmartCardMerkavaId { get; set; }
        public int ClientId { get; set; }
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;

        public virtual AppClient Client { get; set; } = null!;
    }
}
