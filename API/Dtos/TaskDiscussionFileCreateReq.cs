


namespace Api.Dtos
{
    public class TaskDiscussionFileCreateReq
    {
        public string FileAsBase { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public int TaskId { get; set; }
    }
}
