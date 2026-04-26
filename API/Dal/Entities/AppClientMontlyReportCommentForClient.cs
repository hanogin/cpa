using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientMontlyReportCommentForClient
{
    public int ClientMontlyReportCommentForClientId { get; set; }

    public long ClientMonthlyReportId { get; set; }

    public int InsertedByUserId { get; set; }

    public DateTime InsertedDateTime { get; set; }

    public string Comment { get; set; } = null!;

    public virtual AppClientMonthlyReport ClientMonthlyReport { get; set; } = null!;

    public virtual AppUser InsertedByUser { get; set; } = null!;
}
