using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientMontlyReportFile
{
    public int ClientMontlyReportFileId { get; set; }

    public long ClientMontlyReportId { get; set; }

    public int FileId { get; set; }

    public bool IsForSend { get; set; }

    public string? Comment { get; set; }

    public virtual AppClientMonthlyReport ClientMontlyReport { get; set; } = null!;

    public virtual AppFile File { get; set; } = null!;
}
