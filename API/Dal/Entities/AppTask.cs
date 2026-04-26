using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppTask
{
    public int TaskId { get; set; }

    public int OpenByUserId { get; set; }

    public int ClientId { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public int? ParentTaskId { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool IsDelete { get; set; }

    public int TaskStatusId { get; set; }

    public virtual ICollection<AppTaskDiscussion> AppTaskDiscussions { get; set; } = new List<AppTaskDiscussion>();

    public virtual AppClient Client { get; set; } = null!;

    public virtual ICollection<AppTask> InverseParentTask { get; set; } = new List<AppTask>();

    public virtual AppUser OpenByUser { get; set; } = null!;

    public virtual AppTask? ParentTask { get; set; }

    public virtual TTaskStatus TaskStatus { get; set; } = null!;
}
