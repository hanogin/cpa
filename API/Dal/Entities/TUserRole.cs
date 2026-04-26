using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TUserRole
{
    public int UserRoleId { get; set; }

    public string UserRoleDesc { get; set; } = null!;
}
