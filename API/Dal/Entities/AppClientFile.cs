using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientFile
{
    public int ClientFileId { get; set; }

    public int ClientId { get; set; }

    public byte[] File { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string FileType { get; set; } = null!;

    public string? Comment { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual AppClient Client { get; set; } = null!;
}
