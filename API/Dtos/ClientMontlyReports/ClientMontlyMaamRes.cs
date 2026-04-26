namespace API.Dtos.ClientMontlyReports
{
    public class ClientMontlyMaamRes
    {
        public int? ClientMonthlyMaamReportId { get; set; }
        public string TikMasHachnasaNum { get; set; }
        public decimal? IskaotPturot { get; set; }
        public decimal? IskaotChayavot { get; set; }
        public decimal? IskaotMechushav { get; set; }
        public decimal? TsumotLenechasim { get; set; }
        public decimal? Tsumot { get; set; }
        public decimal? Balance { get; set; }
        public DateTime UploadDate { get; set; }
    }
}