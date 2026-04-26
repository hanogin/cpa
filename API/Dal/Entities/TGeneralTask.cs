using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TGeneralTask
{
    public int GeneralTaskId { get; set; }

    public string GeneralTaskDesc { get; set; } = null!;

    public virtual ICollection<AppNote> AppNotes { get; set; } = new List<AppNote>();

    public virtual ICollection<AppUserAttendance> AppUserAttendances { get; set; } = new List<AppUserAttendance>();
}
