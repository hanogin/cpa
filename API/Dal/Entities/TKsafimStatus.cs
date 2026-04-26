using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TKsafimStatus
{
    public int KsafimStatusId { get; set; }

    public string KsafimStatusDesc { get; set; } = null!;

    public string? Color { get; set; }

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();
}
