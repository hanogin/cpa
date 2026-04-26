namespace API.Dal.Entities
{
    public partial class VClient
    {
        public int ClientId { get; set; }
        public string? IdentityNum { get; set; }
        public string? TikMasHachnasaNum { get; set; }
        public string? TikNikuim { get; set; }
        public string? Name { get; set; }
        public int ClientTypeId { get; set; }
        public bool IsSalary { get; set; }
        public bool IsBankReconciliations { get; set; }
        public bool IsMatach { get; set; }
        public string? GreenInvoicingUserName { get; set; }
        public string? GreenInvoicingUserPassword { get; set; }
        public string? TalmudUserName { get; set; }
        public string? TalmudUserPassword { get; set; }
        public string? TalmudLink { get; set; }
        public string? PayPerUserName { get; set; }
        public string? PayPerPassword { get; set; }
        public int MaamReportTypeId { get; set; }
        public bool IsDetailsMaamReport { get; set; }
        public bool IsReportBeinleumi { get; set; }
        public bool IsHachnasaNikuihom { get; set; }
        public bool IsMaamReport { get; set; }
        public bool IsReportAndPayMukdamot { get; set; }
        public int AdvanceAmountToPaid { get; set; }
        public bool IsDivuachHachidKupatG { get; set; }
        public int ClientMonthFee { get; set; }
        public bool IsMilgot { get; set; }
        public bool IsSelfInvoice { get; set; }
        public bool IsTashlumSapakimMasav { get; set; }
        public bool IsMaskorotMasav { get; set; }
        public bool IsTmichaHinuch { get; set; }
        public bool IsMasaReport { get; set; }
        public bool IsSendTlushByMail { get; set; }
        public string? MasHachnasaUserName { get; set; }
        public string? MasHachnasaPassword { get; set; }
        public string? RashamUserName { get; set; }
        public string? RashamPassword { get; set; }
        public string? RashamComment { get; set; }
        public string? DropBoxUserName { get; set; }
        public string? DropBoxPassword { get; set; }
        public string? MisparHishiMikdamot { get; set; }
        public string? HashavshevetUserName { get; set; }
        public string? HashavshevetPassword { get; set; }
        public bool IsMyMsavPaymnet { get; set; }
        public bool? IsSalaryByBunkTransfer { get; set; }
        public bool? IsHomeExpense { get; set; }
        public string? GreenInvoicingComment { get; set; }
        public string? TalmudComment { get; set; }
        public string? PayPerComment { get; set; }
        public string? DropBoxComment { get; set; }
        public string? MasHachnasaComment { get; set; }
        public bool? IsActive { get; set; }
        public string? Address { get; set; }
        public string? Comment { get; set; }
        public string MaamReportTypeDesc { get; set; } = null!;
        public string ClientTypeDesc { get; set; } = null!;
    }
}
