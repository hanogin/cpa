namespace Api.Dtos.Attendance
{
    public class UserAttendanceRes
    {
        public int UserAttendanceId { get; set; }
        public int UserId { get; set; }
        public string UserFullName { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int GeneralTaskId { get; set; }
        public string GeneralTaskDesc { get; set; }
        public DateOnly Date { get; set; }
        public string DayName { get; set; }
        public string StartTime { get; set; }
        public string? EndTime { get; set; }
        public string? HourSum { get; set; }
        public string? Comment { get; set; }
        public bool? IsManuallyUpdated { get; set; }
    }
}
