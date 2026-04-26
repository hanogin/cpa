using API.Dal.Context;
using API.Dal.Context.Interface;
using API.Service;
using API.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GlobalController : ControllerBase
    {
        private IUserService _userService;
        private GlobalService _globalService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;
        private readonly IDapperBaseRepository _con;

        public GlobalController(
            IUserService userService,
            CpaContext context,
            GlobalService globalService,
            IDapperBaseRepository dapperBaseRepositorycon,
            ILogger logger)
        {
            _con = dapperBaseRepositorycon;
            _userService = userService;
            _logger = logger;
            _context = context;
            _globalService = globalService;
        }


        [HttpGet("table/{table}")]
        public IActionResult GetAll(string table)
        {
            return Ok(_globalService.GetTTable(table));
        }

        [HttpGet("table/lastUpdate")]
        public IActionResult GetLastUpdate()
        {
            return Ok(_globalService.GetLastUpdateTTable());
        }

        [HttpGet("table")]
        public IActionResult GetAllTTable()
        {
            return Ok(_globalService.GetAllTTable());
        }

        //        [HttpPost("table")]
        //        public IActionResult Post(TTableCreateReq model)
        //        {
        //            // Check if name alrwady exist
        //            var isExistQuery = @$"if OBJECT_ID('T_ClientType') is not null
        //BEGIN
        //	IF (NOT EXISTS (SELECT * 
        //					 FROM T_ClientType
        //					 WHERE ClientTypeDesc = 'TheSchema' 
        //					 ))
        //				 BEGIN
        //					INSERT UPDATE 
        //				 END

        //END
        //";

        //            var query = $"SELECT {table}Id AS Value, {table}Desc AS Label FROM T_{table}";
        //            return _con.Query<CodeTableRes>(query).ToList();

        //            return Ok(_globalService.GetTTable(table));
        //        }
    }
}
