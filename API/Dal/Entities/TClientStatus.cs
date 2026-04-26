using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TClientStatus
{
    public int ClientStatusId { get; set; }

    public string ClientStatusDesc { get; set; } = null!;

    public string? Color { get; set; }
}
