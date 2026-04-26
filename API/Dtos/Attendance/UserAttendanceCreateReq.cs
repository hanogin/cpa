


using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Attendance
{
    public class UserAttendanceCreateReq
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        public int GeneralTaskId { get; set; }

        public DateOnly? Date { get; set; }


        [StringLength(1000)]
        public string? Comment { get; set; }
    }
}
