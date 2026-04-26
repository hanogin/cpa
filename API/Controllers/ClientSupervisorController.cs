using Api.Dtos.Client;
using API.Dal.Context;
using API.Dal.Entities;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientSupervisorController : BaseController
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public ClientSupervisorController(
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


        [HttpGet("{clientId}")]
        public IActionResult GetAll(int clientId)
        {
            var entity = _context.AppClients.Any(x => x.ClientId == clientId);

            if (entity == null)
            {
                return NotFound();
            }

            var res = _context.AppClientSupervisors
                .Where(x => x.ClientId == clientId)
                .Select(x => new ClientSupervisorLinkRes
                {
                    ClientSupervisorId = x.ClientSupervisorId,
                    UserSupervisorId = x.UserSupervisorId,
                    UserSupervisorFullName = x.UserSupervisor.LastName + " " + x.UserSupervisor.FirstName,
                    SupervisorTypeId = x.SupervisorTypeId,
                    SupervisorTypeDesc = x.SupervisorType.UserSupervisorTypeDesc,
                    Comment = x.Comment,

                    CreatedAt = x.CreatedAt,
                    UpdateAt = x.UpdateAt,
                    CreateBy = x.CreateByNavigation.LastName + " " + x.CreateByNavigation.LastName,
                    UpdateBy = x.UpdateByNavigation.LastName + " " + x.UpdateByNavigation.LastName
                })
                .ToList();

            return Ok(res);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, ClientSupervisorUpdateReq value)
        {
            if (id != value.ClientSupervisorId)
            {
                return NotFound();

            }

            var entity = _context.AppClientSupervisors.Find(id);

            entity.UserSupervisorId = value.UserSupervisorId;
            entity.SupervisorTypeId = value.SupervisorTypeId;
            entity.Comment = value.Comment;

            entity.UpdateBy = CurrentUserId;

            _context.SaveChanges();

            return Ok();
        }

        [HttpPost]
        public IActionResult Create(ClientSupervisorCreateReq value)
        {
            AppClientSupervisor entity = new AppClientSupervisor
            {
                ClientId = value.ClientId,
                UserSupervisorId = value.UserSupervisorId,
                SupervisorTypeId = value.SupervisorTypeId,
                Comment = value.Comment,
                CreateBy = CurrentUserId

            };

            _context.AppClientSupervisors.Add(entity);
            _context.SaveChanges();

            return Ok();
        }

        [HttpDelete]
        [Route("{ClientSupervisorId}")]
        public async Task<IActionResult> DeleteSupervisor(int ClientSupervisorId)
        {
            var entity = _context.AppClientSupervisors.Find(ClientSupervisorId);

            if (entity == null)
            {
                return BadRequest();
            }

            _context.AppClientSupervisors.Where(x => x.ClientSupervisorId == ClientSupervisorId).ExecuteDelete();

            return Ok();
        }
    }
}
