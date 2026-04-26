using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TTaskStatus
{
    public int TaskStatusId { get; set; }

    public string TaskStatusDesc { get; set; } = null!;

    public string? Color { get; set; }

    public virtual ICollection<AppTask> AppTasks { get; set; } = new List<AppTask>();
}
