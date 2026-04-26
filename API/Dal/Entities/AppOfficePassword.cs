using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppOfficePassword
{
    public int OfficeSoftwarePasswordId { get; set; }

    public int? OfficeId { get; set; }

    public int? OfficeUserId { get; set; }

    public string UserName { get; set; } = null!;

    public string? Password { get; set; }

    public string? Comment { get; set; }

    public string? Link { get; set; }

    public string? Name { get; set; }

    public virtual AppOffice? Office { get; set; }

    public virtual AppUser? OfficeUser { get; set; }
}
