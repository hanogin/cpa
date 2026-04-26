using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TMaamReportType
{
    public int MaamReportTypeId { get; set; }

    public string MaamReportTypeDesc { get; set; } = null!;

    public string? Color { get; set; }
}
