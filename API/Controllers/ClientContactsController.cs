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
    public class ClientContactsController : ControllerBase
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public ClientContactsController(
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
            return Ok(_context.AppClientBanks.ToList());
        }

        [HttpGet("client/{clientId}")]
        public IActionResult GetById(int clientId)
        {
            return Ok(_context.AppClientContacts.Where(x => x.ClientId == clientId).ToList());

        }

        [HttpPut("{id}")]
        public IActionResult UpdateClientContact(int id, ClientContactUpdateReq value)
        {
            if (id != value.ClientContactId)
            {
                return BadRequest();
            }

            var entity = _context.AppClientContacts.Find(id);

            if (entity == null)
            {
                return NotFound();
            }


            entity.Name = value.Name;
            entity.Address = value.Address;
            entity.IdentityNum = value.IdentityNum;
            entity.PhoneNumber = value.PhoneNumber;
            entity.EmailAddress = value.EmailAddress;
            entity.RoleDesc = value.RoleDesc;

            _context.SaveChanges();

            return Ok();
        }

        [HttpPost]
        public IActionResult CreateClientContact(ClientContactCreateReq value)
        {
            var eventsdata = _mapper.Map<AppClientContact>(value);

            _context.AppClientContacts.Add(eventsdata);
            _context.SaveChanges();
            return Ok();
        }


        [HttpDelete("{clientContactId}")]
        public IActionResult DeleteClientBank(int clientContactId)
        {
            var entity = _context.AppClientContacts.Where(x => x.ClientContactId == clientContactId).First();

            _context.AppClientContacts.Remove(entity);
            _context.SaveChanges();
            return Ok();
        }
    }
}
