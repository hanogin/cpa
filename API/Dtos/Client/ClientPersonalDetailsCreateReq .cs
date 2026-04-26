


namespace Api.Dtos.Client
{
    public class ClientPersonalDetailsCreateReq
    {
        public int? SupervisorUserId { get; set; }
        public string? IdentityNum { get; set; }
        public string? TikMasHachnasaNum { get; set; }
        public string? TikNikuim { get; set; }
        public string? Name { get; set; }
        public int ClientTypeId { get; set; }
        public bool IsSalary { get; set; }
        public bool IsBankReconciliations { get; set; }
        public bool IsMatach { get; set; }
        public int MaamReportTypeId { get; set; }
        public bool IsDetailsMaamReport { get; set; }
        public bool IsReportBeinleumi { get; set; }
        public bool IsHachnasaNikuihom { get; set; }
        public bool IsMaamReport { get; set; }
        public bool IsReportAndPayMukdamot { get; set; }
        public bool IsHomeExpense { get; set; }
        public decimal AchuzMikdamot { get; set; }
        public bool IsDivuachHachidKupatG { get; set; }
        public int ScharTirchaTypeId { get; set; }
        public decimal? ScharTirchaBeforeMaam { get; set; }
        public string? ScharTirchaComment { get; set; }
        public DateTime? ActivityStartDate { get; set; }
        public bool IsSelfInvoice { get; set; }
        public bool IsTashlumSapakimMasav { get; set; }
        public bool IsMaskorotMasav { get; set; }
        public bool IsTmichaHinuch { get; set; }
        public bool IsMasaReport { get; set; }
        public bool IsSendTlushByMail { get; set; }
        public bool IsActive { get; set; }
        public string? MisparHishiMikdamot { get; set; }
        public bool IsMyMsavPaymnet { get; set; }

        public bool IsMikdamotInOther { get; set; }
        public string? ShhamCardNumber { get; set; }
        public string? ShhamPasword { get; set; }
        public string? Comment { get; set; }
        public string? Address { get; set; }

        public string? MasavMosadSholeach { get; set; }
        public string? MasavNoseMascorot { get; set; }
        public string? MasavNoseSapakim { get; set; }
        public string? MasavNoseGemel { get; set; }
        public string? PaymentSalaryType { get; set; }
        public DateTime? NikuyBamakorToDate { get; set; }
        public decimal? AchuzNikuyBamakor { get; set; }
        public int? SugTipulTypeId { get; set; }
        public int? DivuahNikuimBituachLeumiTypeId { get; set; }
        public int? DivuahNikuimMasAchnasaTypeId { get; set; }
        public int? DivuahMikdamotTypeId { get; set; }
        public int? DivuahMaamReportTypeId { get; set; }
        public bool IsPcn { get; set; }
    }
}
