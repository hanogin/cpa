using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TMikdamotStatus
{
    public int MikdamotStatusId { get; set; }

    public string MikdamotStatusDesc { get; set; } = null!;

    public string? Color { get; set; }

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();
}
