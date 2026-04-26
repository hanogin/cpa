using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppFeedback
{
    public int FeedbackId { get; set; }

    public int UserId { get; set; }

    public int? FeedbackTypeId { get; set; }

    public int? ScreenTypeId { get; set; }

    public string? FeedbackText { get; set; }

    public int Rating { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual TFeedbackType? FeedbackType { get; set; }

    public virtual TScreenType? ScreenType { get; set; }

    public virtual AppUser User { get; set; } = null!;
}
