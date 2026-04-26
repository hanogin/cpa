namespace Api.Dtos.Client
{
    public partial class ClientSoftwarePasswordRes
    {
        public int ClientSoftwarePasswordId { get; set; }
        public int? ClientContactId { get; set; }
        public string? ClientContactFullName { get; set; } = null!;
        public string SoftwareName { get; set; } = null!;
        public string? UserName { get; set; } = null!;
        public string? Password { get; set; }
        public string? Link { get; set; }
        public string? Comment { get; set; }
        public bool IsDelete { get; set; }
        public bool IsActive { get; set; }
        public DateTime InsertedAtDateTime { get; set; }
        public DateTime? UpdateAtDateTime { get; set; }
        public int? UpdateByUserId { get; set; }
        public string? UpdateByUserName { get; set; } = null!;
    }
}
