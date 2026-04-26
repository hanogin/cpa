


namespace Api.Dtos.Client
{
    public class ClientFileUpdateReq
    {
        public int ClientFileId { get; set; }
        public Byte[] File { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string? Comment { get; set; }
    }
}
