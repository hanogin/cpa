


using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Office
{
    public class OfficeContactCreateReq
    {
        [Required, StringLength(50, MinimumLength = 1)]
        public string Name { get; set; } = null!;
        public string? IdentityNum { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? RoleDesc { get; set; }
        public string? Address { get; set; }
    }
}
