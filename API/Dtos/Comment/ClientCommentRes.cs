using Api.Dtos;

namespace API.Dtos.Comment
{
    public class ClientCommentRes
    {
        public Guid ExposedCommentId { get; set; }
        public int CommentTypeId { get; set; }
        public string Comment { get; set; }
        public bool IsPinToTop { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdateBy { get; set; }
    }
}
