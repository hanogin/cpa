namespace Api.Dtos.Client
{
    public class ClientMikdamotEmployeCreateeReq
    {
        public int ClientId { get; set; }
        public string EmployeName { get; set; } = null!;
        public int Amount { get; set; }
        public int PayDateDay { get; set; }
    }
}
