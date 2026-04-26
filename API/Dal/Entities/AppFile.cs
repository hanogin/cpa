using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppFile
{
    public int FileId { get; set; }

    /// <summary>
    /// Wich table file connect to
    /// </summary>
    public int FileTableId { get; set; }

    public int ClientId { get; set; }

    public string FileName { get; set; } = null!;

    public string FileType { get; set; } = null!;

    public int FileSize { get; set; }

    /// <summary>
    /// Uniq name for a file
    /// </summary>
    public string FilePath { get; set; } = null!;

    public byte[]? File { get; set; }

    public DateTime InsertedDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public int? UpdateByUserId { get; set; }

    public DateTime? DeletedDateTime { get; set; }

    public virtual ICollection<AppClientMontlyReportCommentFile> AppClientMontlyReportCommentFiles { get; set; } = new List<AppClientMontlyReportCommentFile>();

    public virtual ICollection<AppClientMontlyReportFile> AppClientMontlyReportFiles { get; set; } = new List<AppClientMontlyReportFile>();

    public virtual AppUser InsertedByUser { get; set; } = null!;

    public virtual AppUser? UpdateByUser { get; set; }
}
