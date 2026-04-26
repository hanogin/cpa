using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Client
{
    public partial class ClientSoftwarePassworUpdateReq
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter a value bigger than {1}")]
        public int ClientSoftwarePasswordId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter a value bigger than {1}")]
        public int? ClientContactId { get; set; }

        [Required]
        [StringLength(100)]
        public string SoftwareName { get; set; } = null!;
        public string? UserName { get; set; } = null!;

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string? Password { get; set; }

        [StringLength(1000)]
        public string? Link { get; set; }

        [StringLength(2000)]
        public string? Comment { get; set; }
    }
}
