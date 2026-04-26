using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientCommentFile
{
    public int ClientCommentFileId { get; set; }

    public long ClientCommentId { get; set; }

    public int FileId { get; set; }
}
