namespace API.Dal.Entities;

public partial class AppClientMonthlyReportCommentFile
{
    public int ClientMonthlyReportCommentFileId { get; set; }

    public int? ClientMontlyReportCommentId { get; set; }

    public int ClientId { get; set; }

    public DateOnly ReportDate { get; set; }

    public string FilePath { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string FileType { get; set; } = null!;

    public DateTime InsertedDateTime { get; set; }

    public int InsertedByUserId { get; set; }

    public virtual AppClientMontlyReportComment? ClientMontlyReportComment { get; set; }
}
