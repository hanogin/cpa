using API.Dal.Context;
using API.Dal.Context.Interface;
using API.Dal.Entities;
using API.Dtos.ClientMontlyReports;
using API.Helper.HelperClass.ClientMonthlyReport;
using API.Service;
using API.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using ILogger = Serilog.ILogger;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers.ClientsMonthly
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsMonthlyReportMaam : BaseController
    {
        private readonly SpRequestService _spRequestService;
        private IUserService _userService;
        private ClientService _clientService;
        private readonly ILogger _logger;
        private readonly CpaContext _context;

        public ClientsMonthlyReportMaam(
            SpRequestService spRequestService,
            IUserService userService,
            CpaContext context,
            ClientService clientService,
            IDapperBaseRepository conDapper,
            ILogger logger)
        {
            _userService = userService;
            _logger = logger;
            _context = context;
            _clientService = clientService;
            _spRequestService = spRequestService;
        }


        // GET api/<ClientsMonthlyMaamReportController>/5
        [HttpGet("{clientMonthlyMaamReportId}")]
        public IActionResult Get(int ClientMonthlyMaamReportId)
        {
            var entity = _context.AppClientMonthlyMaamReports.Find(ClientMonthlyMaamReportId);

            if (entity == null)
            {
                return NotFound();
            }

            ClientMontlyMaamRes res = new ClientMontlyMaamRes
            {
                IskaotChayavot = entity.IskaotChayavot,
                Balance = entity.Balance,
                IskaotMechushav = entity.IskaotMechushav,
                Tsumot = entity.Tsumot,
                TsumotLenechasim = entity.TsumotLenechasim,
                IskaotPturot = entity.IskaotPturot,
                UploadDate = entity.InsertedDateTime,
            };

            return Ok(res);
        }


        [HttpPost("file")]
        public async Task<IActionResult> PostMaamFiles(List<IFormFile> files)
        {
            var reciveDateMonth = DateOnly.Parse(Request.Form["reportDate"]);

            if (files == null || files.Count == 0)
            {
                return BadRequest("No files uploaded.");
            }

            try
            {
                List<AppClient> clients = _context.AppClients.ToList();
                List<MaamReportDataModel> maamReportDataModels = new List<MaamReportDataModel>();

                foreach (var file in files)
                {
                    using (var stream = file.OpenReadStream())
                    {
                        MaamReportDataModel currModel = await ProcessExcelFile(stream, maamReportDataModels, clients);
                        maamReportDataModels.Add(currModel);
                    }
                }

                // Insert new reportMonth for every client that do not have yet
                var sqlQuery = @"
                            INSERT INTO [dbo].[App_ClientMonthlyReport] (ClientId, ReportDate, InsertedByUserId) 
                            SELECT apClient.ClientId, {0}, {1}
                            FROM App_Client apClient
                            WHERE NOT EXISTS (
                                SELECT * 
                                FROM App_ClientMonthlyReport 
                                WHERE ClientId = apClient.ClientId 
                                AND ReportDate = {0}
                            )";
                _context.Database.ExecuteSqlRaw(sqlQuery, reciveDateMonth, CurrentUserId);

                // Get all report month for thair PK
                var existingReports = _context.AppClientMonthlyReports
                        .Where(report => report.ReportDate == reciveDateMonth)
                        .ToList();

                List<AppClientMonthlyMaamReport> maamReport = new List<AppClientMonthlyMaamReport>();

                // Insert maam report data fro every file for evry client
                foreach (var item in maamReportDataModels)
                {
                    // get the current client id by the num
                    var currentClientId = clients.First(x => x.TikMasHachnasaNum == item.TikMasHachnasaNum).ClientId;

                    var currModel = new AppClientMonthlyMaamReport
                    {
                        CreatedFileAtDateTime = item.CreatedFileAtDateTime,
                        Balance = item.Balance,
                        IskaotChayavot = item.IskaotChayavot,
                        IskaotMechushav = item.IskaotMechushav,
                        IskaotPturot = item.IskaotPturot,
                        Tsumot = item.Tsumot,
                        TsumotLenechasim = item.TsumotLenechasim,
                        ClientMonthlyReportId = existingReports.Where(x => x.ClientId == currentClientId && x.ReportDate == reciveDateMonth).First().ClientMonthlyReportId,
                        InsertedByUserId = CurrentUserId
                    };
                    maamReport.Add(currModel);
                }

                var ids = maamReport.Select(x => x.ClientMonthlyReportId).ToList();

                // Get mmam report for delete
                var maamReportsForDelete = _context.AppClientMonthlyMaamReports.Where(x => ids.Contains(x.ClientMonthlyReportId)).ToList();

                _context.AppClientMonthlyMaamReports.RemoveRange(maamReportsForDelete);
                _context.AppClientMonthlyMaamReports.AddRange(maamReport);
                _context.SaveChanges();


                return Ok("Excel files processed successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }

        }

        private async Task<MaamReportDataModel> ProcessExcelFile(Stream stream, List<MaamReportDataModel> mmamModel, List<AppClient> clients)
        {
            MaamReportDataModel currentFile = new MaamReportDataModel();

            using (var package = new ExcelPackage(stream))
            {
                if (package.Workbook.Worksheets.Count == 0)
                {
                    // Handle case where workbook contains no worksheets
                    currentFile.ErrorMessage.Add("אין גליון בקובץ אקסל המצורף");
                }

                string TikMasHachnasaNumPrefix = "ע.מ: ";

                // Assuming there's only one worksheet per Excel file
                var worksheet = package.Workbook.Worksheets[0];

                // get TikMasHachnasaNum
                var TikMasHachnasaNum = worksheet.Cells["A2"].Value?.ToString();
                int prefixIndex = TikMasHachnasaNum.IndexOf(TikMasHachnasaNumPrefix);

                TikMasHachnasaNum = TikMasHachnasaNum.Substring(prefixIndex + TikMasHachnasaNumPrefix.Length);


                // get the date and time of export f ile form the software
                //var timeOfCreateFile = worksheet.Cells["E4"].Value?.ToString();
                //var dateOfCreateFile = worksheet.Cells["F4"].Value?.ToString();

                var IskaotPturot = worksheet.Cells["D6"].Value?.ToString();
                var IskaotChayavot = worksheet.Cells["D7"].Value?.ToString();

                var IskaotMechushav = worksheet.Cells["D8"].Value?.ToString();
                var TsumotLenechasim = worksheet.Cells["D9"].Value?.ToString();
                var Tsumot = worksheet.Cells["D10"].Value?.ToString();
                var Balance = worksheet.Cells["D11"].Value?.ToString();

                currentFile.TikMasHachnasaNum = TikMasHachnasaNum;
                currentFile.IskaotPturot = decimal.Parse(IskaotPturot);
                currentFile.IskaotChayavot = decimal.Parse(IskaotChayavot);
                currentFile.IskaotMechushav = decimal.Parse(IskaotMechushav);
                currentFile.TsumotLenechasim = decimal.Parse(TsumotLenechasim);
                currentFile.Tsumot = decimal.Parse(Tsumot);
                currentFile.Balance = decimal.Parse(Balance);
                //currentFile.CreatedFileAtDateTime = dateTimeOfCreateFile;

                return currentFile;
            }
        }
    }
}
