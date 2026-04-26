


using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Client
{
    public class ClientSupervisorUpdateReq
    {
        [Required(ErrorMessage = "ClientId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "ClientId must be greater than 0")]
        public int ClientSupervisorId { get; set; }

        [Required(ErrorMessage = "UserSupervisorId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "UserSupervisorId must be greater than 0")]
        public int UserSupervisorId { get; set; }

        [Required(ErrorMessage = "SupervisorTypeId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "SupervisorTypeId must be greater than 0")]
        public int SupervisorTypeId { get; set; }

        public string? Comment { get; set; }
    }
}
