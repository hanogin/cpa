using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TSugTipulType
{
    public int SugTipulTypeId { get; set; }

    public string SugTipulTypeDesc { get; set; } = null!;

    public virtual ICollection<AppClient> AppClients { get; set; } = new List<AppClient>();
}
