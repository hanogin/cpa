using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientSupport
{
    public int ClientSupportId { get; set; }

    public int ClientId { get; set; }

    public string? Link { get; set; }

    public string? Comment { get; set; }

    public DateTime InsertedAtDateTime { get; set; }

    public DateTime? UpdateAtDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public int? UpdateByUserId { get; set; }

    public byte[] VerCol { get; set; } = null!;

    public virtual AppClient Client { get; set; } = null!;

    public virtual AppUser InsertedByUser { get; set; } = null!;

    public virtual AppUser? UpdateByUser { get; set; }
}
