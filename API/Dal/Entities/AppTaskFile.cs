namespace API.Dal.Entities
{
    public partial class AppTaskFile
    {
        public int TaskFileId { get; set; }
        public int Taskid { get; set; }
        public byte[] File { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public string FileType { get; set; } = null!;
        public DateTime CreateDate { get; set; }

        public virtual AppTask Task { get; set; } = null!;
    }
}
