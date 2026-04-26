


namespace Api.Dtos
{
    public class TaskUpdateReq
    {
        public int TaskId { get; set; }
        public int? ClientId { get; set; }
        public int TaskStatusId { get; set; }
        //public DateTime StartDate { get; set; }
        //public DateTime DueDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }
        //public bool IsDelete { get; set; }
    }
}
