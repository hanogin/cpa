using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Authenticate
{
    public class UserCreateReq
    {
        [Required]
        public int UserRoleId { get; set; }

        [Required, StringLength(50, MinimumLength = 1)]
        public string FirstName { get; set; } = null!;

        [Required, StringLength(50, MinimumLength = 1)]
        public string LastName { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = null!;

        [Required, StringLength(10, MinimumLength = 10)]
        public string? Phone { get; set; }

        [Required]
        public string Password { get; set; } = null!;

        [Required]

        public bool IsSms { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [StringLength(255)]
        public string? Address { get; set; } = null!;

        [StringLength(9, MinimumLength = 8)]
        public string? IdentityNum { get; set; } = null!;

        public DateTime? BirthDate { get; set; } = null!;

        [StringLength(1000)]
        public string? Comment { get; set; } = null!;
    }
}
