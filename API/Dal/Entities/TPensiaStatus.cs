using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TPensiaStatus
{
    public int PensiaStatusId { get; set; }

    public string PensiaStatusDesc { get; set; } = null!;

    public string? Color { get; set; }

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();
}
