using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TScreenType
{
    public int ScreenTypeId { get; set; }

    public string ScreenTypeDesc { get; set; } = null!;

    public virtual ICollection<AppFeedback> AppFeedbacks { get; set; } = new List<AppFeedback>();
}
