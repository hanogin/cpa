using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientMontlyReportComment
{
    public int ClientMontlyReportCommentId { get; set; }

    public long ClientMonthlyReportId { get; set; }

    public int? ParentId { get; set; }

    public int CommentTypeId { get; set; }

    public string Comment { get; set; } = null!;

    public bool IsPinToTop { get; set; }

    public DateTime InsertedDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public int? UpdateByUserId { get; set; }

    public DateTime? DeletedDateTime { get; set; }

    public byte[] VerCol { get; set; } = null!;

    public virtual ICollection<AppClientMontlyReportCommentFile> AppClientMontlyReportCommentFiles { get; set; } = new List<AppClientMontlyReportCommentFile>();

    public virtual AppClientMonthlyReport ClientMonthlyReport { get; set; } = null!;

    public virtual TMonthlyReportCommentType CommentType { get; set; } = null!;

    public virtual AppUser InsertedByUser { get; set; } = null!;

    public virtual ICollection<AppClientMontlyReportComment> InverseParent { get; set; } = new List<AppClientMontlyReportComment>();

    public virtual AppClientMontlyReportComment? Parent { get; set; }

    public virtual AppUser? UpdateByUser { get; set; }
}
