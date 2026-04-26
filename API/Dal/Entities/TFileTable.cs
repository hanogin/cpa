using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TFileTable
{
    public int FileTableId { get; set; }

    public string FileTableDesc { get; set; } = null!;
}
