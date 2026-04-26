using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientPassword
{
    public int ClientSoftwarePasswordId { get; set; }

    public int? ClientId { get; set; }

    public int? ClientContactId { get; set; }

    public string UserName { get; set; } = null!;

    public string? Password { get; set; }

    public string? Comment { get; set; }

    public string? Link { get; set; }

    public string? Name { get; set; }
}
