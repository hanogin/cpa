


namespace Api.Dtos.Client
{
    public class ClientSearchReq
    {
        public List<int>? userSupervisorId { get; set; }
        public List<int>? clientTypeId { get; set; }
        public bool IsSalary { get; set; }
        public List<int>? DivuahMikdamotTypeId { get; set; }
        public List<int>? DivuahNikuimBituachLeumiTypeId { get; set; }
        public List<int>? divuahNikuimMasAchnasaTypeId { get; set; }
        public List<int>? scharTirchaTypeId { get; set; }
        public bool isBankReconciliations { get; set; }
        public List<int>? divuahMaamReportTypeId { get; set; }
        public bool isPcn { get; set; }
        public bool? isClientActive { get; set; }
    }
}
