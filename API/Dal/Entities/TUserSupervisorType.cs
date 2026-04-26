using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TUserSupervisorType
{
    public int UserSupervisorTypeId { get; set; }

    public string UserSupervisorTypeDesc { get; set; } = null!;

    public virtual ICollection<AppClientSupervisor> AppClientSupervisors { get; set; } = new List<AppClientSupervisor>();
}
