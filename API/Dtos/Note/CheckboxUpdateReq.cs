using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Note
{
    public class CheckboxUpdateReq
    {
        [Required]
        public int NoteCheckboxId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Body { get; set; }

        [Required]
        public bool IsDone { get; set; }
    }
}
