using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TBituachLeumiStatus
{
    public int BituachLeumiStatusId { get; set; }

    public string BituachLeumiStatusDesc { get; set; } = null!;

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();
}
