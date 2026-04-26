using System.ComponentModel.DataAnnotations;

namespace API.Dtos.Note
{
    public class CheckboxCreateReq
    {
        public int NoteId { get; set; }

        [MaxLength(1000)]
        public string Body { get; set; }
    }
}
