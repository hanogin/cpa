using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class THatamotBankStatus
{
    public int HatamotBankStatusId { get; set; }

    public string HatamotBankStatusDesc { get; set; } = null!;

    public string? Color { get; set; }

    public virtual ICollection<AppClientMonthlyReport> AppClientMonthlyReports { get; set; } = new List<AppClientMonthlyReport>();
}
