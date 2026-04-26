


namespace Api.Dtos.Client
{
    public class ClientFileRes
    {
        public int ClientFileId { get; set; }
        public string FileName { get; set; }
        public string? Comment { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
