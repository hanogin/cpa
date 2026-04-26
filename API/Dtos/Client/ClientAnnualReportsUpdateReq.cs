


namespace Api.Dtos.Client
{
    public class ClientAnnualReportsUpdateReq
    {
        public int ClientAnnualReportId { get; set; }
        public int ClientId { get; set; }
        public string ReportYear { get; set; }
        public bool? ReportHaziShnati126 { get; set; }
        public bool? ReportSofShana126 { get; set; }
        public bool? ItkabelHazara126 { get; set; }
        public bool? NishlachChatum126 { get; set; }
        public DateTime? HatamotBankTo { get; set; }
        public DateTime? HatamotSpakimTo { get; set; }
        public bool? ReportCaspi { get; set; }
        public bool? ReportMiluli { get; set; }
        public bool? DocReturnSign { get; set; }
        public bool? SendToMasHachnasaSign { get; set; }
        public bool? SendToRashamSign { get; set; }
        public bool? PkudotNosafotTransferIncom { get; set; }
        public bool? IsSend101 { get; set; }
        public bool? Protocols { get; set; }
        public bool? AsifaShnatit { get; set; }
        public string? Comment { get; set; }
    }
}
