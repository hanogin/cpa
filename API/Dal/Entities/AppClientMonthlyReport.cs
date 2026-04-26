using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientMonthlyReport
{
    public long ClientMonthlyReportId { get; set; }

    public int ClientId { get; set; }

    public DateOnly ReportDate { get; set; }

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

    public string? Comment { get; set; }

    public decimal? BituhLeumiAmount { get; set; }

    public decimal? NikuimAmount { get; set; }

    public decimal? MikdamotAmount { get; set; }

    public decimal? MaamAmount { get; set; }

    public DateTime InsertedAtDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public DateTime? UpdateAtDateTime { get; set; }

    public int? UpdateByUserId { get; set; }

    public byte[] VerCol { get; set; } = null!;

    public decimal? PensiaAmount { get; set; }

    public virtual ICollection<AppClientMonthlyMaamReport> AppClientMonthlyMaamReports { get; set; } = new List<AppClientMonthlyMaamReport>();

    public virtual ICollection<AppClientMonthlyReportHistory> AppClientMonthlyReportHistories { get; set; } = new List<AppClientMonthlyReportHistory>();

    public virtual ICollection<AppClientMontlyReportCommentForClient> AppClientMontlyReportCommentForClients { get; set; } = new List<AppClientMontlyReportCommentForClient>();

    public virtual ICollection<AppClientMontlyReportComment> AppClientMontlyReportComments { get; set; } = new List<AppClientMontlyReportComment>();

    public virtual ICollection<AppClientMontlyReportFile> AppClientMontlyReportFiles { get; set; } = new List<AppClientMontlyReportFile>();

    public virtual TBituachLeumiStatus? BituachLeumiStatus { get; set; }

    public virtual AppClient Client { get; set; } = null!;

    public virtual THatamotBankStatus? HatamotBankStatus { get; set; }

    public virtual THatamotCartisimStatus? HatamotCartisimStatus { get; set; }

    public virtual TKsafimStatus? KsafimStatus { get; set; }

    public virtual TMaamStatus? MaamStatus { get; set; }

    public virtual TMikdamotStatus? MikdamotStatus { get; set; }

    public virtual TNikuimStatus? NikuimStatus { get; set; }

    public virtual TPensiaStatus? PensiaStatus { get; set; }

    public virtual TSacharStatus? SacharStatus { get; set; }

    public virtual TTofes100Status? Tofes100Status { get; set; }

    public virtual AppUser? UpdateByUser { get; set; }
}
