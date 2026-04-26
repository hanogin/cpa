


namespace Api.Dtos.Client
{
    public class ClientFileCreateReq
    {
        public int ClientId { get; set; }
        public string FileAsBase { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string? Comment { get; set; }
    }
}
