namespace API.Dtos.ClientMontlyReports
{
    public class ClientMonthlyReportHistoriesRes
    {
        public long ClientMonthlyReportId { get; set; }
        public string ClientName{ get; set; }
        public string ColumnName { get; set; }
        public string ColumnValue { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
