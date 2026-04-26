using API.Dal.Context;
using API.Dal.Entities;
using API.Dtos.Office;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml.FormulaParsing.Utilities;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers.Office
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficeController : ControllerBase
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public OfficeController(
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
            return Ok(_context.AppOffices.ToList());
        }

        [HttpPost]
        public IActionResult Post(OfficeCreateReq val)
        {
            var entity = new AppOffice()
            {
                Name = val.Name,
                Address = val.Address,
                Comment = val.Comment,
                CpaLicence = val.CpaLicence,
                MisparMeyatzeg = val.MisparMeyatzeg
            };

            _context.AppOffices.Add(entity);
            _context.SaveChanges();

            return Ok();
        }


        [HttpPut("{id}")]
        public IActionResult Put(int id, OfficeUpdateReq value)
        {
            if (id != value.OfficeId)
            {
                return BadRequest();
            }

            var entity = _context.AppOffices.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.Name = value.Name;
            entity.MisparMeyatzeg = value.MisparMeyatzeg;
            entity.CpaLicence = value.CpaLicence;
            entity.Comment = value.Comment;
            entity.Address = value.Address;

            _context.SaveChanges();

            return Ok();
        }
    }
}
