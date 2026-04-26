using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClient
{
    public int ClientId { get; set; }

    public string? IdentityNumBenZug { get; set; }

    public string? TikMasHachnasaNum { get; set; }

    public string? TikNikuim { get; set; }

    public string? Name { get; set; }

    public int ClientTypeId { get; set; }

    public bool IsSalary { get; set; }

    public bool IsBankReconciliations { get; set; }

    public bool IsMatach { get; set; }

    public int DivuahMaamReportTypeId { get; set; }

    public bool IsReportAndPayMukdamot { get; set; }

    public decimal AchuzMikdamot { get; set; }

    public bool IsSelfInvoice { get; set; }

    public bool IsTashlumSapakimMasav { get; set; }

    public bool IsTmichaHinuch { get; set; }

    public bool IsMasaReport { get; set; }

    public bool IsSendTlushByMail { get; set; }

    public string? MisparHishiMikdamot { get; set; }

    public bool IsMyMsavPaymnet { get; set; }

    public bool? IsHomeExpense { get; set; }

    public bool IsActive { get; set; }

    public string? Comment { get; set; }

    public string? Address { get; set; }

    public string? MasavMosadSholeach { get; set; }

    public string? MasavNoseMascorot { get; set; }

    public string? MasavNoseSapakim { get; set; }

    public string? MasavNoseGemel { get; set; }

    public string? PaymentSalaryType { get; set; }

    public bool IsMikdamotInOther { get; set; }

    public DateTime? NikuyBamakorToDate { get; set; }

    public decimal? AchuzNikuyBamakor { get; set; }

    public int? ScharTirchaTypeId { get; set; }

    public int? SugTipulTypeId { get; set; }

    public int DivuahNikuimBituachLeumiTypeId { get; set; }

    public int DivuahNikuimMasAchnasaTypeId { get; set; }

    public int DivuahMikdamotTypeId { get; set; }

    public bool IsPcn { get; set; }

    public decimal? ScharTirchaBeforeMaam { get; set; }

    public string? ScharTirchaComment { get; set; }

    public DateOnly? ActivityStartDate { get; set; }

    public virtual ICollection<AppClientAnnualReport> AppClientAnnualReports { get; set; } = new List<AppClientAnnualReport>();

    public virtual ICollection<AppClientBank> AppClientBanks { get; set; } = new List<AppClientBank>();

    public virtual ICollection<AppClientComment> AppClientComments { get; set; } = new List<AppClientComment>();

    public virtual ICollection<AppClientContact> AppClientContacts { get; set; } = new List<AppClientContact>();

    public virtual ICollection<AppClientFile> AppClientFiles { get; set; } = new List<AppClientFile>();

    public virtual ICollection<AppClientMikdamotEmploye> AppClientMikdamotEmployes { get; set; } = new List<AppClientMikdamotEmploye>();

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();

    public virtual ICollection<AppClientSoftwarePassword> AppClientSoftwarePasswords { get; set; } = new List<AppClientSoftwarePassword>();

    public virtual ICollection<AppClientSupervisor> AppClientSupervisors { get; set; } = new List<AppClientSupervisor>();

    public virtual ICollection<AppClientSupport> AppClientSupports { get; set; } = new List<AppClientSupport>();

    public virtual ICollection<AppNote> AppNotes { get; set; } = new List<AppNote>();

    public virtual ICollection<AppTask> AppTasks { get; set; } = new List<AppTask>();

    public virtual ICollection<AppUserAttendance> AppUserAttendances { get; set; } = new List<AppUserAttendance>();

    public virtual TClientType ClientType { get; set; } = null!;

    public virtual TDivuachType DivuahMaamReportType { get; set; } = null!;

    public virtual TDivuachType DivuahMikdamotType { get; set; } = null!;

    public virtual TDivuachType DivuahNikuimBituachLeumiType { get; set; } = null!;

    public virtual TDivuachType DivuahNikuimMasAchnasaType { get; set; } = null!;

    public virtual TScharTirchaType? ScharTirchaType { get; set; }

    public virtual TSugTipulType? SugTipulType { get; set; }
}
