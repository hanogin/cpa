using Api.Dtos;
using System.ComponentModel.DataAnnotations;

namespace API.Dtos.ClientMontlyReportsComment
{
    public class ClientCommentsUpdateReq
    {
        [Required]
        public Guid ExposedCommentId { get; set; }

        [StringLength(1000)]
        public string Comment { get; set; }
    }
}
