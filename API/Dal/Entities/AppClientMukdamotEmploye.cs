namespace API.Dal.Entities
{
    public partial class AppClientMukdamotEmploye
    {
        public int ClientMukdamotEmployeId { get; set; }
        public int ClientId { get; set; }
        public string EmployeName { get; set; } = null!;
        public int Amount { get; set; }

        public virtual AppClient Client { get; set; } = null!;
    }
}
