using Api.Dtos;
using System.ComponentModel.DataAnnotations;

namespace API.Dtos.ClientMontlyReportsComment
{
    public class ClientMontlyReportCommentsUpdateReq
    {
        [Required]
        public int ClientMontlyReportCommentId { get; set; }

        [StringLength(1000)]
        public string Comment { get; set; }
        public List<FileUploadReq> Files { get; set; }
    }
}
