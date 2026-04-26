using Api.Dtos;
using EmergencyOutSystem.API.Enum;
using System.ComponentModel.DataAnnotations;

namespace API.Dtos.ClientMontlyReportsComment
{
    public class ClientCommentsCreateReq
    {
        [Required]
        public int ClientId { get; set; }

        [StringLength(1000)]
        public string Comment { get; set; }

        [Required]
        public CommentType CommentTypeId { get; set; }
        //public List<FileUploadReq> Files { get; set; }
    }
}
