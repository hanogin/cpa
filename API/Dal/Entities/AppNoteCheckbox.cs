using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppNoteCheckbox
{
    public int NoteCheckboxId { get; set; }

    public int NoteId { get; set; }

    public string Body { get; set; } = null!;

    public bool IsDone { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual AppUser CreatedByNavigation { get; set; } = null!;

    public virtual AppNote Note { get; set; } = null!;

    public virtual AppUser? UpdatedByNavigation { get; set; }
}
