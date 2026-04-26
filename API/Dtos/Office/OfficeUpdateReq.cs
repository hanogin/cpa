


using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Office
{
    public class OfficeUpdateReq
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter a value bigger than {1}")]
        public int OfficeId { get; set; }

        [Required]
        [MaxLength(256)]
        public string Name { get; set; }
        public string? MisparMeyatzeg { get; set; }
        public string? CpaLicence { get; set; }
        public string? Comment { get; set; }
        public string? Address { get; set; }
    }
}
