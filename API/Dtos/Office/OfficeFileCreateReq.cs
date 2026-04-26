


namespace Api.Dtos.Office
{
    public class OfficeFileCreateReq
    {
        public string FileAsBase { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string? Comment { get; set; }
    }
}
