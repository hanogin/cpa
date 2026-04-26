using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientMontlyReportCommentFile
{
    public int ClientMontlyReportCommentFileId { get; set; }

    public int ClientMontlyReportCommentId { get; set; }

    public int FileId { get; set; }

    public virtual AppClientMontlyReportComment ClientMontlyReportComment { get; set; } = null!;

    public virtual AppFile File { get; set; } = null!;
}
