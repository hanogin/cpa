using Api.Dtos.Client;
using API.Dal.Context;
using API.Dal.Entities;
using API.Helper.Extention;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public ClientsController(
            IUserService userService,
            CpaContext context,
            ClientService clientService,
            IMapper mapper,
            ILogger logger)
        {
            _userService = userService;
            _logger = logger;
            _context = context;
            _clientService = clientService;
            _mapper = mapper;
        }


        [HttpGet]
        public IActionResult GetAll([FromQuery] List<int> list, bool isSalary, bool isMikdamot)
        {
            if (isSalary || isMikdamot)
            {
                list = new List<int>();
            }
            var res = _context.AppClients
                .Where(x =>
                (list.Contains(x.ClientType.ClientTypeId) || !list.Any() && !isSalary && !isMikdamot && !isMikdamot)
                  || (isSalary && x.IsSalary || isMikdamot && x.IsMikdamotInOther))
                .Select(x => new ClientSearchRes
                {
                    ClientId = x.ClientId,
                    Name = x.Name,
                    TikMasHachnasaNum = x.TikMasHachnasaNum,
                    TikNikuim = x.TikNikuim,
                    ClientTypeDesc = x.ClientType.ClientTypeDesc,
                    DivuahNikuimBituachLeumiTypeId = x.DivuahMikdamotTypeId,
                    DivuahNikuimMasAchnasaTypeId = x.DivuahNikuimMasAchnasaTypeId,
                    DivuahMikdamotTypeId = x.DivuahMikdamotTypeId,
                    IsSalary = x.IsSalary,
                    IsBankReconciliations = x.IsBankReconciliations,
                    DivuahMaamReportTypeDesc = x.DivuahMaamReportType.DivuachTypeDesc,
                    DivuahMaamReportTypeId = x.DivuahMaamReportTypeId,
                    AchuzMikdamot = x.AchuzMikdamot,
                    IsMikdamotInOther = x.IsMikdamotInOther,
                    DivuahMikdamotTypeDesc = x.DivuahMikdamotType.DivuachTypeDesc,
                    DivuahNikuimBituachLeumiTypeDesc = x.DivuahNikuimBituachLeumiType.DivuachTypeDesc,
                    DivuahNikuimMasAchnasaTypeDesc = x.DivuahNikuimMasAchnasaType.DivuachTypeDesc,
                    ScharTirchaTypeDesc = x.ScharTirchaType.ScharTirchaTypeDesc,
                    IsActive = x.IsActive,
                    UserSupervisors = x.AppClientSupervisors.Select(us => new UserUserSupervisorType
                    {
                        SupervisorTypeId = us.SupervisorTypeId,
                        SupervisorFullName = us.UserSupervisor.LastName + ", " + us.UserSupervisor.FirstName
                    }).ToList()
                })
                .ToList();
            return Ok(res);
        }


        [HttpPost("search-filter")]
        public IActionResult SearchFilter([FromBody] ClientSearchReq request)
        {
            var query = _context.AppClients.AsQueryable();

            if (request.userSupervisorId.HasElements())
            {
                query = query.Where(x => x.AppClientSupervisors.Any(us => request.userSupervisorId.Contains(us.SupervisorTypeId)));
            }

            if (request.clientTypeId.HasElements())
            {
                query = query.Where(x => request.clientTypeId.Contains(x.ClientType.ClientTypeId));
            }

            query = query.Where(x => x.IsSalary == request.IsSalary);

            if (request.DivuahMikdamotTypeId.HasElements())
            {
                query = query.Where(x => request.DivuahMikdamotTypeId.Contains(x.DivuahMikdamotTypeId));
            }

            if (request.DivuahNikuimBituachLeumiTypeId.HasElements())
            {
                query = query.Where(x => request.DivuahNikuimBituachLeumiTypeId.Contains(x.DivuahNikuimBituachLeumiTypeId));
            }

            if (request.divuahNikuimMasAchnasaTypeId.HasElements())
            {
                query = query.Where(x => request.divuahNikuimMasAchnasaTypeId.Contains(x.DivuahNikuimMasAchnasaTypeId));
            }

            if (request.scharTirchaTypeId.HasElements())
            {
                query = query.Where(x => request.scharTirchaTypeId.Contains(x.ScharTirchaTypeId.Value));
            }

            if (request.divuahMaamReportTypeId.HasElements())
            {
                query = query.Where(x => request.divuahMaamReportTypeId.Contains(x.DivuahMaamReportTypeId));
            }

            if (request.isClientActive.HasValue)
            {
                query = query.Where(x => x.IsActive == request.isClientActive);
            }



            query = query.Where(x =>
               x.IsPcn == request.isPcn &&
               //x.IsActive == request.isClientActive &&
               x.IsBankReconciliations == request.isBankReconciliations
           );

            var result = query.Select(x => new ClientSearchRes
            {
                ClientId = x.ClientId,
                Name = x.Name,
                TikMasHachnasaNum = x.TikMasHachnasaNum,
                TikNikuim = x.TikNikuim,
                ClientTypeDesc = x.ClientType.ClientTypeDesc,
                DivuahNikuimBituachLeumiTypeId = x.DivuahMikdamotTypeId,
                DivuahNikuimMasAchnasaTypeId = x.DivuahNikuimMasAchnasaTypeId,
                DivuahMikdamotTypeId = x.DivuahMikdamotTypeId,
                IsSalary = x.IsSalary,
                IsBankReconciliations = x.IsBankReconciliations,
                DivuahMaamReportTypeDesc = x.DivuahMaamReportType.DivuachTypeDesc,
                DivuahMaamReportTypeId = x.DivuahMaamReportTypeId,
                AchuzMikdamot = x.AchuzMikdamot,
                IsMikdamotInOther = x.IsMikdamotInOther,
                DivuahMikdamotTypeDesc = x.DivuahMikdamotType.DivuachTypeDesc,
                DivuahNikuimBituachLeumiTypeDesc = x.DivuahNikuimBituachLeumiType.DivuachTypeDesc,
                DivuahNikuimMasAchnasaTypeDesc = x.DivuahNikuimMasAchnasaType.DivuachTypeDesc,
                ScharTirchaTypeDesc = x.ScharTirchaType.ScharTirchaTypeDesc,
                UserSupervisors = x.AppClientSupervisors.Select(us => new UserUserSupervisorType
                {
                    SupervisorTypeId = us.SupervisorTypeId,
                    SupervisorFullName = us.UserSupervisor.LastName + ", " + us.UserSupervisor.FirstName
                }).ToList()
            }).ToList();

            return Ok(result);
        }



        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var res = _context.AppClients
                .Select(x => new ClientDetailsRes
                {
                    ClientId = x.ClientId,
                    IdentityNumBenZug = x.IdentityNumBenZug,
                    Name = x.Name,
                    TikMasHachnasaNum = x.TikMasHachnasaNum,
                    TikNikuim = x.TikNikuim,
                    //ClientTypeDesc = x.ClientType.ClientTypeDesc,
                    IsSalary = x.IsSalary,
                    IsBankReconciliations = x.IsBankReconciliations,
                    //MaamReportTypeDesc = x.MaamReportType.MaamReportTypeDesc,
                    AchuzMikdamot = x.AchuzMikdamot,
                    Address = x.Address,
                    ScharTirchaTypeId = x.ScharTirchaTypeId,
                    ClientTypeId = x.ClientTypeId,
                    Comment = x.Comment,
                    IsActive = x.IsActive,
                    IsHomeExpense = x.IsHomeExpense,
                    IsMasaReport = x.IsMasaReport,
                    IsMatach = x.IsMatach,
                    IsMyMsavPaymnet = x.IsMyMsavPaymnet,
                    IsReportAndPayMukdamot = x.IsReportAndPayMukdamot,
                    IsSelfInvoice = x.IsSelfInvoice,
                    IsSendTlushByMail = x.IsSendTlushByMail,
                    IsTashlumSapakimMasav = x.IsTashlumSapakimMasav,
                    IsTmichaHinuch = x.IsTmichaHinuch,
                    IsMikdamotInOther = x.IsMikdamotInOther,
                    DivuahMaamReportTypeId = x.DivuahMaamReportTypeId,
                    MisparHishiMikdamot = x.MisparHishiMikdamot,
                    MasavMosadSholeach = x.MasavMosadSholeach,
                    MasavNoseGemel = x.MasavNoseGemel,
                    MasavNoseMascorot = x.MasavNoseMascorot,
                    MasavNoseSapakim = x.MasavNoseSapakim,
                    PaymentSalaryType = x.PaymentSalaryType,
                    AchuzNikuyBamakor = x.AchuzNikuyBamakor,
                    NikuyBamakorToDate = x.NikuyBamakorToDate,
                    DivuahMikdamotTypeId = x.DivuahMikdamotTypeId,
                    DivuahNikuimMasAchnasaTypeId = x.DivuahNikuimMasAchnasaTypeId,
                    DivuahNikuimBituachLeumiTypeId = x.DivuahNikuimBituachLeumiTypeId,
                    SugTipulTypeId = x.SugTipulTypeId,
                    IsPcn = x.IsPcn,
                    ScharTirchaBeforeMaam = x.ScharTirchaBeforeMaam,
                    ScharTirchaComment = x.ScharTirchaComment,
                    ActivityStartDate = x.ActivityStartDate
                })
                .Where(x => x.ClientId == id)
                .ToList();
            return Ok(res);
        }

        [HttpGet("identityNumBenZug/{identityNumBenZug}")]
        public IActionResult GetByIdentityNum(string identityNumBenZug)
        {
            return Ok(!_context.AppClients.Where(x => x.IdentityNumBenZug == identityNumBenZug).Any());
        }

        [HttpGet("tikMasHachnasaNum/{tikMasHachnasaNum}")]
        public IActionResult GקאBטtIkMasHachnasaNum(string tikMasHachnasaNum)
        {
            return Ok(!_context.AppClients.Where(x => x.TikMasHachnasaNum == tikMasHachnasaNum).Any());
        }

        [HttpPut("personalDetails")]
        public IActionResult UpdatePersonalDetails(ClientPersonalDetailsUpdateReq value)
        {
            var eventsdata = _mapper.Map<AppClient>(value);

            _clientService.UpdatePersonalDetails(eventsdata);
            return Ok();
        }

        [HttpPost("personalDetails")]
        public IActionResult CreatePersonalDetails(ClientPersonalDetailsCreateReq value)
        {
            var eventsdata = _mapper.Map<AppClient>(value);

            return Ok(_clientService.CreatePersonalDetails(eventsdata));
        }

        [HttpGet("export-fees")]
        public IActionResult ExportFeesToExcel([FromQuery] int months, [FromQuery] string comment = "")
        {
            if (months < 1 || months > 12)
            {
                return BadRequest("Months must be between 1 and 12");
            }

            // Query all active clients
            var clientsData = _context.AppClients
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToList();

            // Create Excel file using EPPlus
            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Client Fees");

                // Add column headers
                worksheet.Cells[1, 1].Value = "שם לקוח";
                worksheet.Cells[1, 2].Value = "שכר טרחה ללא מעמ";
                worksheet.Cells[1, 3].Value = "כמות חודשים";
                worksheet.Cells[1, 4].Value = "סה\"כ ללא מעמ";
                worksheet.Cells[1, 5].Value = "סה\"כ כולל מעמ";
                worksheet.Cells[1, 6].Value = "הערה";

                // Style column headers
                using (var range = worksheet.Cells[1, 1, 1, 6])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // Add data rows
                int row = 2;
                foreach (var client in clientsData)
                {
                    decimal feeBeforeMaam = client.ScharTirchaBeforeMaam ?? 0;
                    decimal totalBeforeMaam = feeBeforeMaam * months;
                    decimal totalWithMaam = totalBeforeMaam * 1.18m;

                    worksheet.Cells[row, 1].Value = client.Name;
                    worksheet.Cells[row, 2].Value = feeBeforeMaam;
                    worksheet.Cells[row, 2].Style.Numberformat.Format = "#,##0.00";
                    worksheet.Cells[row, 3].Value = months;
                    worksheet.Cells[row, 4].Value = totalBeforeMaam;
                    worksheet.Cells[row, 4].Style.Numberformat.Format = "#,##0.00";
                    worksheet.Cells[row, 5].Value = totalWithMaam;
                    worksheet.Cells[row, 5].Style.Numberformat.Format = "#,##0.00";
                    worksheet.Cells[row, 6].Value = comment ?? "";

                    row++;
                }

                // Auto-fit columns
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Generate file
                var excelBytes = package.GetAsByteArray();
                var fileName = $"ClientFees_{months}Months_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        [HttpGet("export-clients")]
        public IActionResult ExportClientsToExcel()
        {
            // Query all clients with related data
            var clientsData = _context.AppClients
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    x.Name,
                    x.TikMasHachnasaNum,
                    x.TikNikuim,
                    ClientTypeDesc = x.ClientType.ClientTypeDesc,
                    x.IsActive,
                    x.ActivityStartDate,
                    x.ScharTirchaBeforeMaam
                })
                .ToList();

            // Create Excel file using EPPlus
            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Clients");

                // Add column headers
                worksheet.Cells[1, 1].Value = "שם";
                worksheet.Cells[1, 2].Value = "תיק מס הכנסה";
                worksheet.Cells[1, 3].Value = "תיק ניכויים";
                worksheet.Cells[1, 4].Value = "סוג עוסק";
                worksheet.Cells[1, 5].Value = "תאריך התחלת פעילות";
                worksheet.Cells[1, 6].Value = "שכ\"ט חודשי לפני מעמ";
                worksheet.Cells[1, 7].Value = "פעיל/לא פעיל";

                // Style column headers
                using (var range = worksheet.Cells[1, 1, 1, 7])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // Add data rows
                int row = 2;
                foreach (var client in clientsData)
                {
                    worksheet.Cells[row, 1].Value = client.Name;
                    worksheet.Cells[row, 2].Value = client.TikMasHachnasaNum;
                    worksheet.Cells[row, 3].Value = client.TikNikuim;
                    worksheet.Cells[row, 4].Value = client.ClientTypeDesc;
                    worksheet.Cells[row, 5].Value = client.ActivityStartDate?.ToString("dd/MM/yyyy") ?? "";
                    worksheet.Cells[row, 6].Value = client.ScharTirchaBeforeMaam ?? 0;
                    worksheet.Cells[row, 6].Style.Numberformat.Format = "#,##0.00";
                    worksheet.Cells[row, 7].Value = client.IsActive ? "פעיל" : "לא פעיל";

                    row++;
                }

                // Auto-fit columns
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Generate file
                var excelBytes = package.GetAsByteArray();
                var fileName = $"Clients_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
    }
}
