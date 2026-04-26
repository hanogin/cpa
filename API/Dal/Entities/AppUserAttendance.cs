using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppUserAttendance
{
    public int UserAttendanceId { get; set; }

    public int UserId { get; set; }

    public int ClientId { get; set; }

    public int GeneralTaskId { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public string? Comment { get; set; }

    public int InsertedByUserId { get; set; }

    public int? UpdateByUserId { get; set; }

    public DateTime InsertedAtDateTime { get; set; }

    public DateTime? UpdateAtDateTime { get; set; }

    public bool? IsManuallyUpdated { get; set; }

    public virtual AppClient Client { get; set; } = null!;

    public virtual TGeneralTask GeneralTask { get; set; } = null!;

    public virtual AppUser InsertedByUser { get; set; } = null!;

    public virtual AppUser? UpdateByUser { get; set; }

    public virtual AppUser User { get; set; } = null!;
}
