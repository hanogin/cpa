using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TMonthlyReportCommentType
{
    public int MonthlyReportCommentTypeId { get; set; }

    public string MonthlyReportCommentTypeDesc { get; set; } = null!;

    public virtual ICollection<AppClientMontlyReportComment> AppClientMontlyReportComments { get; set; } = new List<AppClientMontlyReportComment>();
}
