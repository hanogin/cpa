namespace Api.Dtos.Client
{
    public class ClientMikdamotEmployeUpdateReq
    {
        public int ClientMikdamotEmployeId { get; set; }
        public string EmployeName { get; set; } = null!;
        public int Amount { get; set; }
        public int PayDateDay { get; set; }
    }
}
