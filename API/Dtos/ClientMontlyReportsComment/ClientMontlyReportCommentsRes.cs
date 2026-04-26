using Api.Dtos;

namespace API.Dtos.ClientMontlyReportsComment
{
    public class ClientMontlyReportCommentsRes
    {
        public int ClientMontlyReportCommentId { get; set; }
        public long ClientMonthlyReportId { get; set; }
        public int CommentTypeId { get; set; }
        public string Comment { get; set; }
        public bool IsPinToTop { get; set; }
        public DateTime InsertedDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public string UpdateByUser { get; set; }
        public string InsertedByUser { get; set; }
        public List<FileRes> Files { get; set; }
        public List<ClientMontlyReportCommentsRes> ChildComments { get; set; }
    }

    //public class ClientMontlyReportCommentsChildRes
    //{
    //    public int ClientMontlyReportCommentId { get; set; }
    //    public int ParentId { get; set; }
    //    public string Comment { get; set; }
    //    public bool IsPinToTop { get; set; }
    //    public DateTime InsertedDateTime { get; set; }
    //    public DateTime? UpdateDateTime { get; set; }
    //    public string UpdateByUser { get; set; }
    //    public string InsertedByUser { get; set; }
    //    public List<FileRes> Files { get; set; }
    //}
}
