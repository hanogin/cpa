using Api.Dtos;
using EmergencyOutSystem.API.Enum;
using System.ComponentModel.DataAnnotations;

namespace API.Dtos.ClientMontlyReportsComment
{
    public class ClientMontlyReportCommentsCreateReq
    {
        [StringLength(1000)]
        public string Comment { get; set; }
        public int ClientId { get; set; }
        public DateOnly ReportDate { get; set; }

        [Required]
        public CommentType CommentTypeId { get; set; }
        public List<FileUploadReq> Files { get; set; }
    }
}
