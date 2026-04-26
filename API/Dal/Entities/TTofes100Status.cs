using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TTofes100Status
{
    public int Tofes100StatusId { get; set; }

    public string Tofes100StatusDesc { get; set; } = null!;

    public string? Color { get; set; }

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();
}
