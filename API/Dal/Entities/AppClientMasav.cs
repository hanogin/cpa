namespace API.Dal.Entities
{
    public partial class AppClientMasav
    {
        public int ClientMasavId { get; set; }
        public int ClientId { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? Sapak { get; set; }
        public string? KupaGemel { get; set; }
        public string? Mosad { get; set; }
        public string? MosadNumber { get; set; }

        public virtual AppClient Client { get; set; } = null!;
    }
}
