namespace API.Dal.MnagmentEntities;

public partial class Feedback
{
    public int FeedbackId { get; set; }

    public Guid ClientId { get; set; }

    public int UserId { get; set; }

    public string FeedbackText { get; set; } = null!;

    public int? Rating { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Client Client { get; set; } = null!;

    public virtual ICollection<FeedbackFile> FeedbackFiles { get; set; } = new List<FeedbackFile>();
}
