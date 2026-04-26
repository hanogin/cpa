namespace API.Dtos.ClientMontlyReports
{
    public class ClientMontlyReportsGetReq
    {
        public DateOnly ReportDate { get; set; }

        public List<int>? ClientId { get; set; }
        public List<int>? ClientTypeId { get; set; }

        public List<int>? EmployeeInChargeUserId { get; set; }

        public List<int>? SacharStatusId { get; set; }

        public List<int>? BituachLeumiStatusId { get; set; }

        public List<int>? NikuimStatusId { get; set; }

        public List<int>? Tofes100Statusd { get; set; }

        public List<int>? PensiaStatusId { get; set; }

        public List<int>? MaamStatusId { get; set; }

        public List<int>? Tofes100StatusId { get; set; }
        public List<int>? KsafimStatusId { get; set; }

        public List<int>? DivuahMaamReportTypeId { get; set; }

        public List<int>? MikdamotStatusId { get; set; }

        public List<int>? HatamotCartisimStatusId { get; set; }

        public List<int>? HatamotBankStatusId { get; set; }

        public List<int>? DivuahMikdamotTypeId { get; set; }
        public List<int>? DivuahNikuimBituachLeumiTypeId { get; set; }
        public List<int>? DivuahNikuimMasAchnasaTypeId { get; set; }


        public bool? IsClientActive { get; set; }
        public bool? IsPcn { get; set; }
    }
}
