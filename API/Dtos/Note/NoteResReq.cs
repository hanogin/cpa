namespace API.Dtos.Note
{
    public class NoteRes
    {
        public int NoteId { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string BgColor { get; set; }
        public bool IsPinned { get; set; }
        public bool IsCheckbox { get; set; }
        public bool IsArchived { get; set; }
        public bool IsDone { get; set; }
        public int? ClientId { get; set; }
        public string ClientFull { get; set; }
        public int? UserId { get; set; }
        public string UserFull { get; set; }
        public int? GeneralTaskId { get; set; }
        public DateTime? DueDate { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string CreatedBy { get; set; }
        public string UpdateBy { get; set; }

        public List<CheckboxResReq>? Checkboxes { get; set; }
    }
}
