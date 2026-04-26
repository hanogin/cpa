using API.Dal.Context;
using API.Dal.Context.Interface;
using API.Dal.Entities;
using API.Dtos.ClientMontlyReports;
using API.Helper.Extention;
using API.Helper.Util;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers.ClientsMonthly
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsMonthlyReportController : BaseController
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;
        private readonly IDapperBaseRepository _conDapper;

        private readonly IMapper _mapper;
        public ClientsMonthlyReportController(
            IUserService userService,
            CpaContext context,
            ClientService clientService,
            IDapperBaseRepository conDapper,
            IMapper mapper,
            ILogger logger)
        {
            _userService = userService;
            _logger = logger;
            _context = context;
            _clientService = clientService;
            _mapper = mapper;
            _conDapper = conDapper;
        }


        [HttpGet("log")]
        // recive paramter ClientId, ReportDate 
        public IActionResult GetActionLog(int clientId, DateOnly reportMonth)
        {
            var res = _context.AppClientMonthlyReportHistories
                .Where(x=> x.ClientMonthlyReport.ClientId == clientId && x.ClientMonthlyReport.ReportDate == reportMonth)
                .Select(x =>new ClientMonthlyReportHistoriesRes
            {
                ClientMonthlyReportId = x.ClientMonthlyReportId,
                ClientName = x.ClientMonthlyReport.Client.Name,
                ColumnName = GlobalUtil.GetDictionaryValueAsString(x.ColumnName),
                ColumnValue = x.ColumnValue,
                CreatedBy = x.CreatedByNavigation.LastName + " " + x.CreatedByNavigation.FirstName,
                CreatedAt = x.CreatedAt
            }).ToList();

            return Ok(res);
        }

        [HttpPost("search")]
        public IActionResult SearchClientsMonthlyReport(ClientMontlyReportsGetReq request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("ReportDate", request.ReportDate.ToDateTime(TimeOnly.MinValue), DbType.DateTime);
            parameters.Add("UserSupervisorId", GlobalUtil.ToDataTable(request.EmployeeInChargeUserId), DbType.Object, ParameterDirection.Input);
            parameters.Add("IsClientActive", request.IsClientActive);
            parameters.Add("IsPcn", request.IsPcn);
            parameters.Add("ClientTypeId", GlobalUtil.ToDataTable(request.ClientTypeId), DbType.Object, ParameterDirection.Input);
            parameters.Add("DivuahMikdamotTypeId", GlobalUtil.ToDataTable(request.DivuahMikdamotTypeId), DbType.Object, ParameterDirection.Input);
            parameters.Add("DivuahNikuimMasAchnasaTypeId", GlobalUtil.ToDataTable(request.DivuahNikuimMasAchnasaTypeId), DbType.Object, ParameterDirection.Input);
            parameters.Add("DivuahNikuimBituachLeumiTypeId", GlobalUtil.ToDataTable(request.DivuahNikuimBituachLeumiTypeId), DbType.Object, ParameterDirection.Input);
            parameters.Add("ClientId", GlobalUtil.ToDataTable(request.ClientId), DbType.Object, ParameterDirection.Input);
            parameters.Add("@DivuahMaamReportTypeId", GlobalUtil.ToDataTable(request.DivuahMaamReportTypeId), DbType.Object, ParameterDirection.Input);
            parameters.Add("NikuimStatusId", GlobalUtil.ToDataTable(request.NikuimStatusId), DbType.Object, ParameterDirection.Input);
            parameters.Add("PensiaStatusId", GlobalUtil.ToDataTable(request.PensiaStatusId), DbType.Object, ParameterDirection.Input);
            parameters.Add("Tofes100StatusId", GlobalUtil.ToDataTable(request.Tofes100StatusId), DbType.Object, ParameterDirection.Input);
            parameters.Add("SacharStatusId", GlobalUtil.ToDataTable(request.SacharStatusId), DbType.Object, ParameterDirection.Input);
            parameters.Add("BituachLeumiStatusId", GlobalUtil.ToDataTable(request.BituachLeumiStatusId), DbType.Object, ParameterDirection.Input);
            parameters.Add("MikdamotStatusId", GlobalUtil.ToDataTable(request.MikdamotStatusId), DbType.Object, ParameterDirection.Input);
            parameters.Add("MaamStatusId", GlobalUtil.ToDataTable(request.MaamStatusId), DbType.Object, ParameterDirection.Input);
            parameters.Add("HatamotCartisimStatusId", GlobalUtil.ToDataTable(request.HatamotCartisimStatusId), DbType.Object, ParameterDirection.Input);
            parameters.Add("HatamotBankStatusId", GlobalUtil.ToDataTable(request.HatamotBankStatusId), DbType.Object, ParameterDirection.Input);
            parameters.Add("KsafimStatusId", GlobalUtil.ToDataTable(request.KsafimStatusId), DbType.Object, ParameterDirection.Input);

            var result = _conDapper.QuerySP<ClientMontlyReportsRes>("usp_GetClient", parameters).ToList();

            return Ok(result);
        }

        [HttpPost]
        public IActionResult PostClientsMonthlyReport(ClientMontlyReportsCreateReq value)
        {
            // Validation
            // Get the supervisor and eployy in chorge from db

            var MontlyReportEntity = new AppClientMonthlyReport();

            MontlyReportEntity.ReportDate = DateOnly.FromDateTime(value.ReportDate);
            MontlyReportEntity.ClientId = value.ClientId;
            MontlyReportEntity.SacharStatusId = value.SacharStatusId;
            MontlyReportEntity.BituachLeumiStatusId = value.BituachLeumiStatusId;
            MontlyReportEntity.NikuimStatusId = value.NikuimStatusId;
            MontlyReportEntity.PensiaStatusId = value.PensiaStatusId;
            MontlyReportEntity.Tofes100StatusId = value.Tofes100StatusId;
            MontlyReportEntity.MaamStatusId = value.MaamStatusId;
            MontlyReportEntity.MikdamotStatusId = value.MikdamotStatusId;
            MontlyReportEntity.KsafimStatusId = value.KsafimStatusId;
            MontlyReportEntity.HatamotBankStatusId = value.HatamotBankStatusId;
            MontlyReportEntity.HatamotCartisimStatusId = value.HatamotCartisimStatusId;
            MontlyReportEntity.BituhLeumiAmount = value.BituhLeumiAmount;
            MontlyReportEntity.NikuimAmount = value.NikuimAmount;
            MontlyReportEntity.MikdamotAmount = value.MikdamotAmount;
            MontlyReportEntity.MaamAmount = value.MaamAmount;
            MontlyReportEntity.PensiaAmount = value.PensiaAmount;


            // Default
            MontlyReportEntity.InsertedByUserId = CurrentUserId;


            // check if value.PropName containe Id
            if (value.PropName.Contains("Id"))
            {
                var id = ReflectionHelper.GetPropertyValueAsString(value, value.PropName);
                string tableName = $"T_{value.PropName.Replace("Id", "")}"; // Derive table name dynamically
                string columnDesc = $"{value.PropName.Replace("Id", "Desc")}"; // Derive table name dynamically
                var description = _conDapper.Query<string>($"SELECT {columnDesc} FROM {tableName} WHERE {value.PropName} = {id}").FirstOrDefault();

                MontlyReportEntity.AppClientMonthlyReportHistories.Add(new AppClientMonthlyReportHistory
                {
                    ClientMonthlyReportId = MontlyReportEntity.ClientMonthlyReportId,
                    CreatedBy = CurrentUserId,
                    ColumnName = value.PropName,
                    ColumnValue = description

                });
            }
    

            _context.AppClientMonthlyReports.Add(MontlyReportEntity);

            _context.SaveChanges();

            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult PutClientsMonthlyReport(long id, ClientMontlyReportsUpdateReq value)
        {
            // Validation
            // Check if the client of this report is active

            if (id != value.ClientMonthlyReportId)
            {
                return BadRequest();
            }

            var entity = _context.AppClientMonthlyReports.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.SacharStatusId = value.SacharStatusId;
            entity.BituachLeumiStatusId = value.BituachLeumiStatusId;
            entity.NikuimStatusId = value.NikuimStatusId;
            entity.PensiaStatusId = value.PensiaStatusId;
            entity.Tofes100StatusId = value.Tofes100StatusId;
            entity.MaamStatusId = value.MaamStatusId;
            entity.MikdamotStatusId = value.MikdamotStatusId;
            entity.KsafimStatusId = value.KsafimStatusId;
            entity.HatamotBankStatusId = value.HatamotBankStatusId;
            entity.HatamotCartisimStatusId = value.HatamotCartisimStatusId;
            entity.BituhLeumiAmount = value.BituhLeumiAmount;
            entity.NikuimAmount = value.NikuimAmount;
            entity.MikdamotAmount = value.MikdamotAmount;
            entity.MaamAmount = value.MaamAmount;
            entity.PensiaAmount = value.PensiaAmount;

            entity.UpdateByUserId = CurrentUserId;


            // check if value.PropName containe Id
            if (value.PropName.Contains("Id"))
            {
                var currentSTatusId = ReflectionHelper.GetPropertyValueAsString(value, value.PropName);
                string tableName = $"T_{value.PropName.Replace("Id", "")}"; // Derive table name dynamically
                string columnDesc = $"{value.PropName.Replace("Id", "Desc")}"; // Derive table name dynamically
                var description = _conDapper.Query<string>($"SELECT {columnDesc} FROM {tableName} WHERE {value.PropName} = {currentSTatusId}").FirstOrDefault();

                entity.AppClientMonthlyReportHistories.Add(new AppClientMonthlyReportHistory
                {
                    ClientMonthlyReportId = entity.ClientMonthlyReportId,
                    CreatedBy = CurrentUserId,
                    ColumnName = value.PropName,
                    ColumnValue = description
                });
            }


          

            _context.SaveChanges();

            return Ok();
        }
    }
}
