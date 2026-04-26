using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TempStarterTable
{
    public int NamePk { get; set; }

    public bool IsActive { get; set; }

    public DateTime InsertedDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public int? UpdateByUserId { get; set; }

    public DateTime? DeletedDateTime { get; set; }

    public byte[] VerCol { get; set; } = null!;

    public virtual AppUser InsertedByUser { get; set; } = null!;

    public virtual AppUser? UpdateByUser { get; set; }
}
