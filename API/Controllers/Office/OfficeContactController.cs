using Api.Dtos.Office;
using API.Dal.Context;
using API.Dal.Entities;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers.Office
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficeContactController : BaseController
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public OfficeContactController(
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
        public IActionResult Get()
        {
            return Ok(_context.AppOfficeContacts
                .Where(x => !x.DeletedDateTime.HasValue && x.IsActive)
                .ToList());
        }

        [HttpPost]
        public IActionResult Post(OfficeContactCreateReq val)
        {
            var count = _context.AppOffices.Count();

            if (count > 1)
            {
                return BadRequest();
            }

            int? mainOfficeId = _context.AppOffices.FirstOrDefault()?.OfficeId;


            if (mainOfficeId == null)
            {
                return BadRequest();
            }

            var entity = new AppOfficeContact()
            {
                OfficeId = mainOfficeId.Value,
                Name = val.Name,
                RoleDesc = val.RoleDesc,
                EmailAddress = val.EmailAddress,
                IdentityNum = val.IdentityNum,
                PhoneNumber = val.PhoneNumber,
                Address = val.Address,

                // Default
                InsertedDateTime = DateTime.Now,
                InsertedByUserId = CurrentUserId,
                IsActive = true
            };

            _context.AppOfficeContacts.Add(entity);
            _context.SaveChanges();

            return Ok();
        }


        [HttpPut("{id}")]
        public IActionResult Put(int id, OfficeContactUpdateReq value)
        {
            // Default
            if (id != value.OfficeContactId)
            {
                return BadRequest();
            }

            var entity = _context.AppOfficeContacts
                                 .Where(x => x.OfficeContactId == value.OfficeContactId && !x.DeletedDateTime.HasValue)
                                 .FirstOrDefault();

            if (entity == null)
            {
                return NotFound();
            }

            entity.Name = value.Name;
            entity.RoleDesc = value.RoleDesc;
            entity.EmailAddress = value.EmailAddress;
            entity.IdentityNum = value.IdentityNum;
            entity.PhoneNumber = value.PhoneNumber;
            entity.Address = value.Address;

            // Default
            entity.UpdateByUserId = CurrentUserId;
            entity.UpdateDateTime = DateTime.Now;

            _context.SaveChanges();

            return Ok();
        }


        [HttpDelete("{officeContactId}")]
        public IActionResult DeleteClientBank(int officeContactId)
        {
            var entity = _context.AppOfficeContacts.Find(officeContactId);

            if (entity == null)
            {
                return NotFound();
            }

            _context.AppOfficeContacts.Remove(entity);
            _context.SaveChanges();
            return Ok();
        }
    }
}
