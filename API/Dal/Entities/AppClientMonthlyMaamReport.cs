using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientMonthlyMaamReport
{
    public int ClientMonthlyMaamReportId { get; set; }

    public long ClientMonthlyReportId { get; set; }

    public decimal? IskaotPturot { get; set; }

    public decimal? IskaotChayavot { get; set; }

    public decimal? IskaotMechushav { get; set; }

    public decimal? TsumotLenechasim { get; set; }

    public decimal? Tsumot { get; set; }

    public decimal? Balance { get; set; }

    public DateTime? CreatedFileAtDateTime { get; set; }

    public DateTime InsertedDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public byte[] VerCol { get; set; } = null!;

    public virtual AppClientMonthlyReport ClientMonthlyReport { get; set; } = null!;

    public virtual AppUser InsertedByUser { get; set; } = null!;
}
