using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TNoteType
{
    public int NoteTypeId { get; set; }

    public string NoteTypeDesc { get; set; } = null!;
}
