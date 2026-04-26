using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Office
{
    public class OfficeCreateReq
    {
        [Required]
        [MaxLength(256)]
        public string Name { get; set; }
        public string? MisparMeyatzeg { get; set; }
        public string? CpaLicence { get; set; }
        public string? Comment { get; set; }
        public string? Address { get; set; }
    }
}
