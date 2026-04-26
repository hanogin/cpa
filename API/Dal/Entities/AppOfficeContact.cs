using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppOfficeContact
{
    public int OfficeContactId { get; set; }

    public int OfficeId { get; set; }

    public string Name { get; set; } = null!;

    public string? IdentityNum { get; set; }

    public string? PhoneNumber { get; set; }

    public string? EmailAddress { get; set; }

    public string? RoleDesc { get; set; }

    public string? Address { get; set; }

    public bool IsActive { get; set; }

    public DateTime InsertedDateTime { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public int? UpdateByUserId { get; set; }

    public DateTime? DeletedDateTime { get; set; }

    public byte[] VerCol { get; set; } = null!;

    public virtual AppUser InsertedByUser { get; set; } = null!;

    public virtual AppOffice Office { get; set; } = null!;

    public virtual AppUser? UpdateByUser { get; set; }
}
