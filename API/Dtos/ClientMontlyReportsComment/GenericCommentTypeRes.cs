namespace API.Dtos.ClientMontlyReportsComment
{
    public class GenericCommentTypeRes
    {
        public int CommentTypeId { get; set; }
        public string CommentTypeDesc { get; set; }
        public List<ClientMontlyReportCommentsRes> Comments { get; set; }
    }
}
