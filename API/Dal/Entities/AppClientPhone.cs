namespace API.Dal.Entities
{
    public partial class AppClientPhone
    {
        public int ClientPhoneId { get; set; }
        public int ClientId { get; set; }
        public string PhoneNumber { get; set; } = null!;

        public virtual AppClient Client { get; set; } = null!;
    }
}
