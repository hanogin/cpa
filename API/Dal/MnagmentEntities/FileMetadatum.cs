namespace API.Dal.MnagmentEntities;

public partial class FileMetadatum
{
    public int FileId { get; set; }

    public string FileName { get; set; } = null!;

    public int FileSize { get; set; }

    public string FileExtension { get; set; } = null!;

    public string FileType { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public DateTime UploadDate { get; set; }

    public bool IsUploadedToS3 { get; set; }

    public virtual ICollection<FeedbackFile> FeedbackFiles { get; set; } = new List<FeedbackFile>();
}
