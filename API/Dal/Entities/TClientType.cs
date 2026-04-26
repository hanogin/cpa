using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TClientType
{
    public int ClientTypeId { get; set; }

    public string ClientTypeDesc { get; set; } = null!;

    public string? Color { get; set; }

    public virtual ICollection<AppClient> AppClients { get; set; } = new List<AppClient>();
}
