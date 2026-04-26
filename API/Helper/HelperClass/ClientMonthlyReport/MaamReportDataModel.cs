namespace API.Helper.HelperClass.ClientMonthlyReport
{
    public class MaamReportDataModel
    {
        public string FileName { get; set; }
        public string TikMasHachnasaNum { get; set; }
        public decimal? IskaotPturot { get; set; }
        public decimal? IskaotChayavot { get; set; }
        public decimal? IskaotMechushav { get; set; }
        public decimal? TsumotLenechasim { get; set; }
        public decimal? Tsumot { get; set; }
        public decimal? Balance { get; set; }
        public DateTime? CreatedFileAtDateTime { get; set; }

        public DateOnly AsmachtaFrom { get; set; }
        public DateOnly AsmachtaTo { get; set; }
        public bool IsValid { get; set; }
        public List<string> ErrorMessage { get; set; }
    }
}
