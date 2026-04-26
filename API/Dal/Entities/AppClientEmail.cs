namespace API.Dal.Entities
{
    public partial class AppClientEmail
    {
        public int EmailId { get; set; }
        public int ClientId { get; set; }
        public string EmailAddress { get; set; } = null!;

        public virtual AppClient Client { get; set; } = null!;
    }
}
