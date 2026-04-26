using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TScharTirchaType
{
    public int ScharTirchaTypeId { get; set; }

    public string ScharTirchaTypeDesc { get; set; } = null!;

    public virtual ICollection<AppClient> AppClients { get; set; } = new List<AppClient>();
}
