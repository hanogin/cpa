using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class THatamotCartisimStatus
{
    public int HatamotCartisimStatusId { get; set; }

    public string HatamotCartisimStatusDesc { get; set; } = null!;

    public string? Color { get; set; }

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();
}
