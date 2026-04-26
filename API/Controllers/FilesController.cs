using Amazon.S3;
using API.Dal.Context;
using API.Dal.Context.Interface;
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
    public class FilesController : BaseController
    {
        private readonly IAmazonS3 _s3Client;

        private IUserService _userService;
        private ClientService _clientService;
        //private AmazonS3Service _amazonS3Service;
        private readonly IDapperBaseRepository _con;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public FilesController(
            IUserService userService,
            CpaContext context,
            ClientService clientService,
            //AmazonS3Service amazonS3Service,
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
            //_amazonS3Service = amazonS3Service;
        }

        [HttpGet("{id}")]
        public ActionResult GetFile(int id)
        {
            var entity = _context.AppFiles.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            var fileName = HttpUtility.UrlEncode(entity.FileName, Encoding.UTF8);

            Response.Headers.Add("x-file-name", fileName);
            Response.Headers.Add("Access-Control-Expose-Headers", "x-file-name");
            return File(entity.File, entity.FileType);
        }

        //[HttpGet("presigned-url")]
        //public ActionResult GetPreSign([FromQuery] List<string> fileNames)
        //{
        //    Guid myGuid = new Guid("6e92a1fc-df9e-43a8-8727-bf48367aeaac");
        //    var presignedUrls = _amazonS3Service.GeneratePreSignedUrls(fileNames, myGuid);
        //    return Ok(presignedUrls);
        //}



        //// GET: api/<FilesController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}


        //// POST api/<FilesController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<FilesController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<FilesController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
