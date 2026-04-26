


using System.ComponentModel.DataAnnotations;

namespace Api.Dtos
{
    public class TaskCreateReq
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        public int OpenByUserId { get; set; }
        //public DateTime StartDate { get; set; }
        //public DateTime DueDate { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
