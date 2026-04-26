using Api.Dtos;
using EmergencyOutSystem.API.Enum;
using System.ComponentModel.DataAnnotations;

namespace API.Dtos.ClientMontlyReportsComment
{
    public class ClientMontlyReportCommentsChildCreateReq
    {
        public int ParentId { get; set; }
        public int ClientId { get; set; }

        [StringLength(1000)]
        public string Comment { get; set; }
        public DateOnly ReportDate { get; set; }
        public CommentType CommentTypeId { get; set; }
        public List<FileUploadReq>? Files { get; set; }
    }
}
