namespace API.Dal.MnagmentEntities;

public partial class FeedbackFile
{
    public int FeedbackFileId { get; set; }

    public int FeedbackId { get; set; }

    public int FileId { get; set; }

    public virtual Feedback Feedback { get; set; } = null!;

    public virtual FileMetadatum File { get; set; } = null!;
}
