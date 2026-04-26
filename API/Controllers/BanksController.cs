using Api.Dtos.Client;
using API.Dal.Context;
using API.Dal.Entities;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using EmergencyOutSystem.API.Enum;
using Microsoft.AspNetCore.Mvc;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BanksController : BaseController
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public BanksController(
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
        public IActionResult GetAll()
        {
            if(CurrentUser.UserRoleId != (int)UserRole.Admin)
            {
                return BadRequest();
            }
            return Ok(_context.AppClientBanks.ToList());
        }

        [HttpGet("client/{clientId}")]
        public IActionResult GetById(int clientId)
        {
            return Ok(_context.AppClientBanks.Where(x => x.ClientId == clientId).ToList());

        }

        [HttpPut("{clientBankId}")]
        public IActionResult UpdateCLientBank(int clientBankId, ClientBankUpdateReq value)
        {
            var eventsdata = _mapper.Map<AppClientBank>(value);

            var entity = _context.AppClientBanks.Where(x => x.ClientBankId == value.ClientBankId).First();

            entity.Name = eventsdata.Name;
            entity.UserName = eventsdata.UserName;
            entity.Password = eventsdata.Password;
            entity.Link = eventsdata.Link;

            _context.SaveChanges();

            return Ok();
        }

        [HttpPost]
        public IActionResult CreateClientBank(ClientBankCreateReq value)
        {
            var eventsdata = _mapper.Map<AppClientBank>(value);

            _context.AppClientBanks.Add(eventsdata);
            _context.SaveChanges();
            return Ok();
        }


        [HttpDelete("{clientBankId}")]
        public IActionResult DeleteClientBank(int clientBankId)
        {
            var entity = _context.AppClientBanks.Where(x => x.ClientBankId == clientBankId).First();

            _context.AppClientBanks.Remove(entity);
            _context.SaveChanges();
            return Ok();
        }
    }
}
