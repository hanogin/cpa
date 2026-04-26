


namespace Api.Dtos.Client
{
    public class ClientBankUpdateReq
    {
        public int ClientBankId { get; set; }
        public string Name { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Link { get; set; }
    }
}
