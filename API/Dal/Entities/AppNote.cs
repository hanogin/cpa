using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppNote
{
    public int NoteId { get; set; }

    public int? ClientId { get; set; }

    public int? UserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Body { get; set; }

    public string? BgColor { get; set; }

    public bool IsPinned { get; set; }

    public bool IsCheckbox { get; set; }

    public bool IsArchived { get; set; }

    public bool IsDone { get; set; }

    public int? GeneralTaskId { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ICollection<AppNoteCheckbox> AppNoteCheckboxes { get; set; } = new List<AppNoteCheckbox>();

    public virtual AppClient? Client { get; set; }

    public virtual AppUser? CreatedByNavigation { get; set; }

    public virtual TGeneralTask? GeneralTask { get; set; }

    public virtual AppUser? UpdatedByNavigation { get; set; }

    public virtual AppUser? User { get; set; }
}
