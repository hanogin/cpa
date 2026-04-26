namespace API.Dal.Entities
{
    public partial class AppClientMasavDetail
    {
        public int ClientMasavDetailsId { get; set; }
        public int ClientId { get; set; }
        public string? Sapak { get; set; }
        public string? KupaGemel { get; set; }
        public string? Mosad { get; set; }
        public string? MosadNumber { get; set; }

        public virtual AppClient Client { get; set; } = null!;
    }
}
