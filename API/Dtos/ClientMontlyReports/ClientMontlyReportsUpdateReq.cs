namespace API.Dtos.ClientMontlyReports
{
    public class ClientMontlyReportsUpdateReq
    {
        public long ClientMonthlyReportId { get; set; }
        public int? SacharStatusId { get; set; }
        public int? BituachLeumiStatusId { get; set; }
        public int? NikuimStatusId { get; set; }
        public int? PensiaStatusId { get; set; }
        public int? Tofes100StatusId { get; set; }
        public int? MaamStatusId { get; set; }
        public int? MikdamotStatusId { get; set; }
        public int? KsafimStatusId { get; set; }
        public int? HatamotBankStatusId { get; set; }
        public int? HatamotCartisimStatusId { get; set; }
        public decimal? BituhLeumiAmount { get; set; }
        public decimal? NikuimAmount { get; set; }
        public decimal? MikdamotAmount { get; set; }
        public decimal? MaamAmount { get; set; }
        public decimal? PensiaAmount { get; set; }
        public string? Comment { get; set; }

        /// <summary>
        /// The name of the property that we inserted value
        /// </summary>
        public string PropName { get; set; }
    }
}
