using Api.Dtos.Client;
using API.Dal.Context;
using API.Dal.Context.Interface;
using API.Dal.Entities;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsAnnualReportController : ControllerBase
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;
        IDapperBaseRepository _conDapper;

        private readonly IMapper _mapper;
        public ClientsAnnualReportController(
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
            _conDapper = conDapper;
            _mapper = mapper;
        }


        [HttpGet("{year}")]
        public IActionResult GetByDate(string year)
        {
            //List<ClientAnnualReportsRes> res = _context.AppClients.Where(x => x.IsActive).Select(
            //    x => new ClientAnnualReportsRes
            //    {
            //        ClientId = x.ClientId,
            //        Name = x.Name,
            //    }).ToList();

            //foreach (var item in res)
            //{
            //    var currRes = _context.AppClientAnnualReports.Where(x => x.ClientId == item.ClientId && x.ReportDate == date).FirstOrDefault();
            //    if (currRes is not null)
            //    {
            //        item.ClientAnnualReportId = currRes.ClientAnnualReportId;
            //        item.ClientId = currRes.ClientId;
            //        item.IsSend101 = currRes.IsSend101;
            //        item.Comment = currRes.Comment;
            //        item.HatamotBankTo = currRes.HatamotBankTo;
            //        item.HatamotSpakimTo = currRes.HatamotSpakimTo;
            //        item.AsifaShnatit = currRes.AsifaShnatit;
            //        item.DocReturnSign = currRes.DocReturnSign;
            //        item.ReportHaziShnati126 = currRes.ReportHaziShnati126;
            //        item.ReportCaspi = currRes.ReportCaspi;
            //        item.Protocols = currRes.Protocols;
            //        item.SendToRashamSign = currRes.SendToRashamSign;
            //        item.ItkabelHazara126 = currRes.ItkabelHazara126;
            //        item.NishlachChatum126 = currRes.NishlachChatum126;
            //        item.PkudotNosafotTransferIncom = currRes.PkudotNosafotTransferIncom;
            //        item.ReportMiluli = currRes.ReportMiluli;
            //        item.ReportSofShana126 = currRes.ReportSofShana126;
            //        item.SendToMasHachnasaSign = currRes.SendToMasHachnasaSign;
            //    }
            //}

            var query = @"
                        SELECT 
                          ClientAnnualReportId = repo.ClientAnnualReportId,
                          ClientId = cli.ClientId,
                          Name = cli.Name,
                          IdentityNumBenZug = cli.identityNumBenZug,
                          IsSend101 = repo.IsSend101,
                          Comment = repo.Comment,
                          HatamotBankTo = repo.HatamotBankTo,
                          HatamotSpakimTo = repo.HatamotSpakimTo,
                          AsifaShnatit = repo.AsifaShnatit,
                          DocReturnSign = repo.DocReturnSign,
                          ReportHaziShnati126 = repo.ReportHaziShnati126,
                          ReportCaspi = repo.ReportCaspi,
                          Protocols = repo.Protocols,
                          SendToRashamSign = repo.SendToRashamSign,
                          ItkabelHazara126 = repo.ItkabelHazara126,
                          NishlachChatum126 = repo.NishlachChatum126,
                          PkudotNosafotTransferIncom = repo.PkudotNosafotTransferIncom,
                          ReportMiluli = repo.ReportMiluli,
                          ReportSofShana126 = repo.ReportSofShana126,
                          SendToMasHachnasaSign = repo.SendToMasHachnasaSign
                        FROM App_Client cli
                         LEFT JOIN App_ClientAnnualReport repo on repo.clientId = cli.clientId AND repo.ReportYear = @ReportYear
	                    WHERE cli.IsActive = 1
                            ";

            var res = _conDapper.Query<ClientAnnualReportsRes>(query, new { ReportYear = year });

            return Ok(res);


            //var result = (from client in _context.AppClients
            //              join clientAnnualReport in _context.AppClientAnnualReports on client.ClientId equals clientAnnualReport.ClientId into ClientReport
            //              from cliReport in ClientReport.DefaultIfEmpty()
            //              where client.IsActive && (cliReport.ReportDate == date || !_context.AppClientAnnualReports.Any(x => x.ClientId == client.ClientId && x.ReportDate != date))
            //              select new ClientAnnualReportsRes
            //              {
            //                  ClientAnnualReportId = cliReport.ClientAnnualReportId,
            //                  ClientId = client.ClientId,
            //                  Name = client.Name,
            //                  IdentityNum = client.IdentityNum,
            //                  IsSend101 = cliReport.IsSend101,
            //                  Comment = cliReport.Comment,
            //                  HatamotBankTo = cliReport.HatamotBankTo,
            //                  HatamotSpakimTo = cliReport.HatamotSpakimTo,
            //                  AsifaShnatit = cliReport.AsifaShnatit,
            //                  DocReturnSign = cliReport.DocReturnSign,
            //                  ReportHaziShnati126 = cliReport.ReportHaziShnati126,
            //                  ReportCaspi = cliReport.ReportCaspi,
            //                  Protocols = cliReport.Protocols,
            //                  SendToRashamSign = cliReport.SendToRashamSign,
            //                  ItkabelHazara126 = cliReport.ItkabelHazara126,
            //                  NishlachChatum126 = cliReport.NishlachChatum126,
            //                  PkudotNosafotTransferIncom = cliReport.PkudotNosafotTransferIncom,
            //                  ReportMiluli = cliReport.ReportMiluli,
            //                  ReportSofShana126 = cliReport.ReportSofShana126,
            //                  SendToMasHachnasaSign = cliReport.SendToMasHachnasaSign
            //              }).ToList();

            //result = result.DistinctBy(x => x.ClientId).ToList();


            //return Ok(result);
        }

        [HttpPut]
        public IActionResult Put(ClientAnnualReportsUpdateReq value)
        {

            var eventsdata = _mapper.Map<AppClientAnnualReport>(value);
            _context.Entry(eventsdata).State = EntityState.Modified;
            _context.SaveChanges();

            //_clientService.UpdatePersonalDetails(eventsdata);
            return Ok();
        }

        [HttpPost]
        public IActionResult Post(ClientAnnualReportsCreateReq value)
        {

            var eventsdata = _mapper.Map<AppClientAnnualReport>(value);
            _context.AppClientAnnualReports.Add(eventsdata);
            _context.SaveChanges();

            return Ok();
        }
    }
}
