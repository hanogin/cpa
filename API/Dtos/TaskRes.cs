namespace Api.Dtos
{
    public class TaskRes
    {
        public int TaskId { get; set; }
        public int TaskStatusId { get; set; }
        public string TaskStatusDescription { get; set; }
        public int ClientId { get; set; }
        public string ClientFullName { get; set; }
        public string OpenBuUser { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public int? ParentTaskId { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsDelete { get; set; }
    }
}
