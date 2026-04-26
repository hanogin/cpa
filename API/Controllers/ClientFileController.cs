using Api.Dtos.Client;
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

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientFileController : ControllerBase
    {
        private IUserService _userService;
        private ClientService _clientService;
        private readonly IDapperBaseRepository _con;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public ClientFileController(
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


        [HttpGet("file/{clientFileId}")]
        public ActionResult<ClientFileRes> GetFile(int clientFileId)
        {
            var file = _context.AppClientFiles.Where(x => x.ClientFileId == clientFileId).First();
            var fileName = HttpUtility.UrlEncode(file.FileName, Encoding.UTF8);

            Response.Headers.Add("x-file-name", fileName);
            Response.Headers.Add("Access-Control-Expose-Headers", "x-file-name");
            return File(file.File, file.FileType);
        }

        [HttpGet("client/{clientId}")]
        public ActionResult<List<ClientFileRes>> GetFileNames(int clientId)
        {
            var res = _context.AppClientFiles.Where(x => x.ClientId == clientId)
                .Select(x => new ClientFileRes
                {
                    ClientFileId = x.ClientFileId,
                    Comment = x.Comment,
                    CreateDate = x.CreateDate,
                    FileName = x.FileName,
                    UpdateDate = x.UpdateDate,
                })
                .ToList();

            return res;
        }


        [HttpPost]
        public void PostFile([FromBody] ClientFileCreateReq file)
        {
            var entity = new AppClientFile
            {
                ClientId = file.ClientId,
                Comment = file.Comment,
                File = Convert.FromBase64String(file.FileAsBase),
                CreateDate = DateTime.Now,
                FileName = file.FileName,
                FileType = file.FileType,
            };

            _context.AppClientFiles.Add(entity);
            _context.SaveChanges();
        }

        [HttpDelete("{clientFileId}")]
        public void PostFile(int clientFileId)
        {
            var query = "DELETE FROM App_CLientFile WHERE ClientFileId = @ClientFileId";
            _con.Execute(query, new { ClientFileId = clientFileId });
        }
    }
}
