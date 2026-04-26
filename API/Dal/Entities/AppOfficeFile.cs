using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppOfficeFile
{
    public int OfficeFileId { get; set; }

    public int OfficeId { get; set; }

    public byte[]? File { get; set; }

    public string? FileName { get; set; }

    public string? FileType { get; set; }

    public bool IsActive { get; set; }

    public DateTime InsertedDateTime { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public int? UpdateByUserId { get; set; }

    public DateTime? DeletedDateTime { get; set; }

    public byte[] VerCol { get; set; } = null!;

    public virtual AppUser InsertedByUser { get; set; } = null!;

    public virtual AppOffice Office { get; set; } = null!;

    public virtual AppUser? UpdateByUser { get; set; }
}
