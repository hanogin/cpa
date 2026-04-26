


namespace Api.Dtos
{
    public class FileRes
    {
        public int ClientMontlyReportFileId { get; set; }
        public int FileId { get; set; }
        public string FileName { get; set; }
        public bool? IsForSend { get; set; }
        public DateTime InsertedDateTime { get; set; }
        public string InsertedBy { get; set; }
        public string Comment { get; set; }
    }
}
