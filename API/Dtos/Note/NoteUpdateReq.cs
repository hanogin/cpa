using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Note
{
    public class NoteUpdateReq
    {
        public int NoteId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Title { get; set; } = null!;

        [MaxLength(3000)]
        public string? Body { get; set; }

        [Required]
        public bool IsPinned { get; set; }

        [Required]
        public bool IsCheckbox { get; set; }
        public int? GeneralTaskId { get; set; }
        public int? ClientId { get; set; }
        public int? UserId { get; set; }

        public DateTime? DueDate { get; set; }

        [MaxLength(300)]
        public List<string>? Checkbox { get; set; }
    }
}
