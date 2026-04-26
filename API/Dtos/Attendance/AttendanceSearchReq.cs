namespace Api.Dtos.Attendance
{
    public class AttendanceSearchReq
    {
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public int? UserId { get; set; }
    }
}
