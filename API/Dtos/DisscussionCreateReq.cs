namespace Api.Dtos
{
    public class DisscussionCreateReq
    {
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public string Body { get; set; }
    }
}
