


using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Attendance
{
    public class UserAttendanceUpdateReq
    {
        [Required]
        public int UserAttendanceId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public int GeneralTaskId { get; set; }

        [Required]
        public DateOnly Date { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }
    }
}
