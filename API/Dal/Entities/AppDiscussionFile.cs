using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppDiscussionFile
{
    public int DiscussionFileId { get; set; }

    public int TaskDiscussionId { get; set; }

    public byte[] File { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string FileType { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public virtual AppTaskDiscussion DiscussionFile { get; set; } = null!;
}
