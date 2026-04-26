namespace API.Dtos.ClientMontlyReports
{
    public class ClientMontlyReportsRes
    {
        public int? ClientMonthlyReportId { get; set; }
        public int ClientId { get; set; }
        public string ClientTypeDesc { get; set; }
        public int EmployeeInChargeUserId { get; set; }
        public int EmployeeSacharUserId { get; set; }
        public string clientName { get; set; }

        public string supervisorFullName { get; set; }
        public string employeeInChargeFullName { get; set; }

        public int ClientTypeId { get; set; }
        public int? SacharStatusId { get; set; }
        public int? BituachLeumiStatusId { get; set; }
        public int? NikuimStatusId { get; set; }
        public int? PensiaStatusId { get; set; }
        public decimal? PensiaAmount { get; set; }

        public int? Tofes100StatusId { get; set; }
        public int? MaamStatusId { get; set; }
        public int? MikdamotStatusId { get; set; }
        public int? KsafimStatusId { get; set; }
        public int? HatamotBankStatusId { get; set; }
        public int? HatamotCartisimStatusId { get; set; }

        public decimal? BituhLeumiAmount { get; set; }
        public decimal? NikuimAmount { get; set; }

        public decimal? MikdamotAmount { get; set; }
        public decimal? MaamAmount { get; set; }
        public int? ClientMonthlyMaamReportId { get; set; }

        public bool? IsSalary { get; set; }

        public int DivuahNikuimBituachLeumiTypeId { get; set; }
        public int DivuahNikuimMasAchnasaTypeId { get; set; }
        public int DivuahMikdamotTypeId { get; set; }
        public int DivuahMaamReportTypeId { get; set; }
        public string UserSupervisor { get; set; }
        public bool IsClientActive { get; set; }
        public bool? IsPcn { get; set; }
    }
}