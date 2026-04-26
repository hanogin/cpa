using API.Dal.Context;
using API.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Data;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers.Test
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenericSPController : BaseController
    {
        private readonly SpRequestService _spRequestService;

        public GenericSPController(SpRequestService spRequestService)
        {
            _spRequestService = spRequestService;
        }

        // GET: api/<GenericSPController>
        [HttpPost]
        public DataTable? Post(GenericSPReq param)
        {
            return _spRequestService.GetData(param);
            //return Ok(new ResponseData(spRequest.GetData(configurationManager, "usp_GetAllSupported")));

            //return new string[] { "value1", "value2" };
        }
    }
}
