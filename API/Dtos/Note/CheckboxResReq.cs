namespace API.Dtos.Note
{
    public class CheckboxResReq
    {
        public int NoteCheckboxId { get; set; }
        public int NoteId { get; set; }
        public string Body { get; set; }
        public bool IsDone { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string? UpdateBy { get; set; }
    }
}
