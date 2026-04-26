using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TMaamStatus
{
    public int MaamStatusId { get; set; }

    public string? MaamStatusDesc { get; set; }

    public string? Color { get; set; }

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();
}
