


namespace Api.Dtos.Office
{
    public class OfficeContactUpdateReq
    {
        public int OfficeContactId { get; set; }
        public string Name { get; set; } = null!;
        public string? IdentityNum { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? RoleDesc { get; set; }
        public string? Address { get; set; }
    }
}
