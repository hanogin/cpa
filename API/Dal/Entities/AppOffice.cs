using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppOffice
{
    public int OfficeId { get; set; }

    public string Name { get; set; } = null!;

    public string? MisparMeyatzeg { get; set; }

    public string? CpaLicence { get; set; }

    public string? Address { get; set; }

    public string? Comment { get; set; }

    public virtual ICollection<AppOfficeContact> AppOfficeContacts { get; set; } = new List<AppOfficeContact>();

    public virtual ICollection<AppOfficeFile> AppOfficeFiles { get; set; } = new List<AppOfficeFile>();

    public virtual ICollection<AppOfficePassword> AppOfficePasswords { get; set; } = new List<AppOfficePassword>();
}
