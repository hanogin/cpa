using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TNikuimStatus
{
    public int NikuimStatusId { get; set; }

    public string NikuimStatusDesc { get; set; } = null!;

    public string? Color { get; set; }

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();
}
