using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientSupervisor
{
    public int ClientSupervisorId { get; set; }

    public int ClientId { get; set; }

    public int UserSupervisorId { get; set; }

    public int SupervisorTypeId { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreateBy { get; set; }

    public DateTime? UpdateAt { get; set; }

    public int? UpdateBy { get; set; }

    public virtual AppClient Client { get; set; } = null!;

    public virtual AppUser CreateByNavigation { get; set; } = null!;

    public virtual TUserSupervisorType SupervisorType { get; set; } = null!;

    public virtual AppUser? UpdateByNavigation { get; set; }

    public virtual AppUser UserSupervisor { get; set; } = null!;
}
