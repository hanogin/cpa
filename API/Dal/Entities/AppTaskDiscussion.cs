using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppTaskDiscussion
{
    public int TaskDiscussionId { get; set; }

    public int TaskId { get; set; }

    public int UserId { get; set; }

    public DateTime CreateDate { get; set; }

    public string Body { get; set; } = null!;

    public bool IsDelete { get; set; }

    public virtual AppDiscussionFile? AppDiscussionFile { get; set; }

    public virtual AppTask Task { get; set; } = null!;

    public virtual AppUser User { get; set; } = null!;
}
