using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TFeedbackType
{
    public int FeedbackTypeId { get; set; }

    public string? FeedbackTypeDesc { get; set; }

    public virtual ICollection<AppFeedback> AppFeedbacks { get; set; } = new List<AppFeedback>();
}
