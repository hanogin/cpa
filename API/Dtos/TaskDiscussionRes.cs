namespace Api.Dtos
{
    public class TaskDiscussionRes
    {
        public int TaskId { get; set; }
        public DateTime CreateDate { get; set; }
        public string OpenBuUser { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public List<DiscussionRes> Discussion { get; set; }

    }

    public class DiscussionRes
    {
        public int TaskDiscussionId { get; set; }
        public string UserFullName { get; set; }
        public DateTime CreateDate { get; set; }
        public string Body { get; set; }
        public bool IsDelete { get; set; }
        public List<DiscussionFileRes> Files { get; set; }

    }

    public class DiscussionFileRes
    {
        public int DiscussionFileId { get; set; }
        public string FileName { get; set; }
    }
}
