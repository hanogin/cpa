using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientContact
{
    public int ClientContactId { get; set; }

    public int ClientId { get; set; }

    public string Name { get; set; } = null!;

    public string? IdentityNum { get; set; }

    public string? PhoneNumber { get; set; }

    public string? EmailAddress { get; set; }

    public string? RoleDesc { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<AppClientSoftwarePassword> AppClientSoftwarePasswords { get; set; } = new List<AppClientSoftwarePassword>();

    public virtual AppClient Client { get; set; } = null!;
}
