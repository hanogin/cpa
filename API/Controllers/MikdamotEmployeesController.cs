using Api.Dtos.Client;
using API.Dal.Context;
using API.Dal.Entities;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MikdamotEmployeesController : ControllerBase
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public MikdamotEmployeesController(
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


        [HttpGet("client/{clientId}")]
        public IActionResult GetById(int clientId)
        {
            return Ok(_context.AppClientMikdamotEmployes.Where(x => x.ClientId == clientId).ToList());

        }

        [HttpPut]
        public IActionResult UpdateClientMikdamotEmployy(ClientMikdamotEmployeUpdateReq value)
        {
            var eventsdata = _mapper.Map<AppClientMikdamotEmploye>(value);

            var entity = _context.AppClientMikdamotEmployes.Where(x => x.ClientMikdamotEmployeId == value.ClientMikdamotEmployeId).First();

            entity.EmployeName = eventsdata.EmployeName;
            entity.Amount = eventsdata.Amount;
            entity.PayDateDay = eventsdata.PayDateDay;

            _context.SaveChanges();

            return Ok();
        }

        [HttpPost]
        public IActionResult CreateClientMikdamotEmployy(ClientMikdamotEmployeCreateeReq value)
        {
            var eventsdata = _mapper.Map<AppClientMikdamotEmploye>(value);

            _context.AppClientMikdamotEmployes.Add(eventsdata);
            _context.SaveChanges();
            return Ok();
        }

        [HttpDelete("{clientMukdamotEmployeId}")]
        public IActionResult DeleteClientMikdamotEmployy(int clientMukdamotEmployeId)
        {
            var entity = _context.AppClientMikdamotEmployes.Where(x => x.ClientMikdamotEmployeId == clientMukdamotEmployeId).First();

            _context.AppClientMikdamotEmployes.Remove(entity);
            _context.SaveChanges();
            return Ok();
        }
    }
}
