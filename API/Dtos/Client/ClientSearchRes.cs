


namespace Api.Dtos.Client
{
    public class ClientSearchRes
    {
        public int ClientId { get; set; }
        public string? TikMasHachnasaNum { get; set; }
        public string? TikNikuim { get; set; }
        public string? Name { get; set; }
        public int ClientTypeId { get; set; }
        public bool IsSalary { get; set; }
        public bool IsBankReconciliations { get; set; }
        public bool IsMatach { get; set; }
        public string? GreenInvoicingUserName { get; set; }
        public string? GreenInvoicingUserPassword { get; set; }
        public string? GreenInvoicingComment { get; set; }
        public string? TalmudUserName { get; set; }
        public string? TalmudUserPassword { get; set; }
        public string? TalmudComment { get; set; }
        public string? TalmudLink { get; set; }
        public string? PayPerUserName { get; set; }
        public string? PayPerPassword { get; set; }
        public string? PayPerComment { get; set; }
        public int DivuahMaamReportTypeId { get; set; }
        public bool IsReportAndPayMukdamot { get; set; }
        public decimal AchuzMikdamot { get; set; }
        public int ScharTirchaTypeId { get; set; }
        public string ScharTirchaTypeDesc { get; set; }
        public decimal? ScharTirchaBeforeMaam { get; set; }
        public string? ScharTirchaComment { get; set; }
        public bool IsMilgot { get; set; }
        public bool IsSelfInvoice { get; set; }
        public bool IsTashlumSapakimMasav { get; set; }
        public bool IsMaskorotMasav { get; set; }
        public bool IsTmichaHinuch { get; set; }
        public bool IsMasaReport { get; set; }
        public bool IsSendTlushByMail { get; set; }
        public bool IsMikdamotInOther { get; set; }
        public string? MasHachnasaUserName { get; set; }
        public string? MasHachnasaPassword { get; set; }
        public string? MasHachnasaComment { get; set; }
        public string? RashamUserName { get; set; }
        public string? RashamPassword { get; set; }
        public string? RashamComment { get; set; }
        public string? DropBoxUserName { get; set; }
        public string? DropBoxPassword { get; set; }
        public string? DropBoxComment { get; set; }
        public string? MisparHishiMikdamot { get; set; }
        public string? HashavshevetUserName { get; set; }
        public string? HashavshevetPassword { get; set; }
        public string? HashavshevetComment { get; set; }
        public bool IsMyMsavPaymnet { get; set; }
        public bool? IsHomeExpense { get; set; }
        public bool IsActive { get; set; }
        public bool? IsSalaryByBunkTransfer { get; set; }
        public string? Comment { get; set; }
        public string? Address { get; set; }
        public string ClientTypeDesc { get; set; }
        public string DivuahMaamReportTypeDesc { get; set; }
        public int? SugTipulTypeId { get; set; }
        public int? DivuahNikuimBituachLeumiTypeId { get; set; }
        public string DivuahNikuimBituachLeumiTypeDesc { get; set; }
        public int? DivuahNikuimMasAchnasaTypeId { get; set; }
        public string DivuahNikuimMasAchnasaTypeDesc { get; set; }
        public int? DivuahMikdamotTypeId { get; set; }
        public string DivuahMikdamotTypeDesc { get; set; }
        public List<UserUserSupervisorType> UserSupervisors { get; set; }
    }
}
