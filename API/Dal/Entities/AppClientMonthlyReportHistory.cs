using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientMonthlyReportHistory
{
    public long ClientMonthlyReportHistoryId { get; set; }

    public long ClientMonthlyReportId { get; set; }

    public string ColumnName { get; set; } = null!;

    public string ColumnValue { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public virtual AppClientMonthlyReport ClientMonthlyReport { get; set; } = null!;

    public virtual AppUser CreatedByNavigation { get; set; } = null!;
}
