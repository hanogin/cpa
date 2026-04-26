using Api.Dtos.Office;
using API.Dal.Context;
using API.Dal.Context.Interface;
using API.Dal.Entities;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Web;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers.Office
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficeFilesController : BaseController
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IDapperBaseRepository _con;


        private readonly IMapper _mapper;
        public OfficeFilesController(
            IUserService userService,
            CpaContext context,
            ClientService clientService,
            IDapperBaseRepository dapperBaseRepositorycon,
            IMapper mapper,
            ILogger logger)
        {
            _userService = userService;
            _logger = logger;
            _context = context;
            _clientService = clientService;
            _mapper = mapper;
            _con = dapperBaseRepositorycon;
        }


        [HttpGet("{officeFileId}")]
        public ActionResult<OfficeFileRes> GetFile(int officeFileId)
        {
            var file = _context.AppOfficeFiles.Where(x => x.OfficeFileId == officeFileId).First();
            var fileName = HttpUtility.UrlEncode(file.FileName, Encoding.UTF8);

            Response.Headers.Add("x-file-name", fileName);
            Response.Headers.Add("Access-Control-Expose-Headers", "x-file-name");
            return File(file.File, file.FileType);
        }

        [HttpGet]
        public ActionResult<List<OfficeFileRes>> GetFileNames()
        {
            var res = _context.AppOfficeFiles.Where(x => x.IsActive && !x.DeletedDateTime.HasValue)
                .Select(x => new OfficeFileRes
                {
                    OfficeFileId = x.OfficeFileId,
                    FileName = x.FileName,
                    InsertedDateTime = x.InsertedDateTime,
                    InsertedByUserName = x.InsertedByUser.LastName + " " + x.InsertedByUser.FirstName
                })
                .ToList();

            return res;
        }


        [HttpPost]
        public IActionResult PostFile([FromBody] OfficeFileCreateReq file)
        {
            int? mainOfficeId = _context.AppOffices.FirstOrDefault()?.OfficeId;

            if (mainOfficeId == null)
            {
                return BadRequest();
            }

            var entity = new AppOfficeFile
            {
                OfficeId = mainOfficeId.Value,
                //Comment = file.Comment,
                File = Convert.FromBase64String(file.FileAsBase),
                FileName = file.FileName,
                FileType = file.FileType,
                InsertedByUserId = CurrentUserId,

                IsActive = true,
                InsertedDateTime = DateTime.Now
            };

            _context.AppOfficeFiles.Add(entity);
            _context.SaveChanges();

            return Ok();
        }

        [HttpDelete("{officeFileId}")]
        public void DeleteFIle(int officeFileId)
        {
            var query = "DELETE FROM App_OfficeFile WHERE OfficeFileId = @officeFileId";
            _con.Execute(query, new { OfficeFileId = officeFileId });
        }
    }
}
