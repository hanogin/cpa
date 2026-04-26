


namespace Api.Dtos.Client
{
    public class ClientSupervisorLinkRes
    {
        public int ClientSupervisorId { get; set; }
        public int UserSupervisorId { get; set; }
        public string UserSupervisorFullName { get; set; }
        public int SupervisorTypeId { get; set; }
        public string SupervisorTypeDesc { get; set; }
        public string? Comment { get; set; }
        public string CreateBy { get; set; }
        public string UpdateBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdateAt { get; set; }
    }
}
