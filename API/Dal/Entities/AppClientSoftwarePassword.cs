using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientSoftwarePassword
{
    public int ClientSoftwarePasswordId { get; set; }

    public int ClientId { get; set; }

    public int? ClientContactId { get; set; }

    public string SoftwareName { get; set; } = null!;

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public string? Link { get; set; }

    public string? Comment { get; set; }

    public bool IsDelete { get; set; }

    public bool IsActive { get; set; }

    public DateTime InsertedAtDateTime { get; set; }

    public DateTime? UpdateAtDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public int? UpdateByUserId { get; set; }

    public byte[] VerCol { get; set; } = null!;

    public virtual AppClient Client { get; set; } = null!;

    public virtual AppClientContact? ClientContact { get; set; }

    public virtual AppUser InsertedByUser { get; set; } = null!;

    public virtual AppUser? UpdateByUser { get; set; }
}
