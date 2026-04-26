

using Api.Dtos.Client;
using API.Dal.Context;
using API.Dal.Entities;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ILogger = Serilog.ILogger;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientSoftwarePasswordController : BaseController
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public ClientSoftwarePasswordController(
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


        /// <summary>
        /// Get all software password of spesific client
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("{clientId}")]
        public IActionResult GetById(int clientId)
        {
            var res = _context.AppClientSoftwarePasswords
                .Where(x => x.ClientId == clientId && x.IsDelete == false)
                .Select(x => new ClientSoftwarePasswordRes
                {
                    ClientSoftwarePasswordId = x.ClientSoftwarePasswordId,
                    ClientContactId = x.ClientContactId,
                    ClientContactFullName = x.ClientContact.Name,
                    SoftwareName = x.SoftwareName,
                    UserName = x.UserName,
                    Password = x.Password,
                    Link = x.Link,
                    Comment = x.Comment,
                    InsertedAtDateTime = x.InsertedAtDateTime,
                    UpdateAtDateTime = x.UpdateAtDateTime,
                    UpdateByUserName = x.UpdateByUser.LastName + " " + x.UpdateByUser.LastName,
                    IsActive = x.IsActive,
                })
                .ToList();

            return Ok(res);
        }

        [HttpPost]
        public IActionResult CreateClientPassword(ClientSoftwarePassworCreateReq value)
        {
            var entity = new AppClientSoftwarePassword
            {
                ClientId = value.ClientId,
                ClientContactId = value.ClientContactId,
                Comment = value.Comment,
                Link = value.Link,
                SoftwareName = value.SoftwareName,
                Password = value.Password,
                UserName = value.UserName,

                UpdateByUserId = CurrentUserId,
                InsertedAtDateTime = DateTime.Now,
                InsertedByUserId = CurrentUserId,
                IsDelete = false,
                IsActive = true
            };


            _context.AppClientSoftwarePasswords.Add(entity);
            _context.SaveChanges();
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateClientPassword(int id, ClientSoftwarePassworUpdateReq value)
        {
            if (id != value.ClientSoftwarePasswordId)
            {
                return BadRequest();
            }

            var entity = _context.AppClientSoftwarePasswords.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.ClientContactId = value.ClientContactId;
            entity.SoftwareName = value.SoftwareName;
            entity.UserName = value.UserName;
            entity.Password = value.Password;
            entity.ClientContactId = value.ClientContactId;
            entity.Link = value.Link;
            entity.Comment = value.Comment;

            entity.UpdateByUserId = CurrentUserId;
            entity.UpdateAtDateTime = DateTime.Now;

            _context.SaveChanges();

            return Ok();
        }


        [HttpPut("isActive/{id}")]
        public IActionResult UpdateClientPassword(int id, ClientSoftwarePassworUpdateActiveReq value)
        {
            if (id != value.ClientSoftwarePasswordId)
            {
                return BadRequest();
            }

            var entity = _context.AppClientSoftwarePasswords.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.UpdateByUserId = CurrentUserId;
            entity.UpdateAtDateTime = DateTime.Now;
            entity.IsActive = value.IsActive.Value;

            _context.SaveChanges();

            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteClientBank(int id)
        {
            var entity = _context.AppClientSoftwarePasswords.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.IsDelete = true;
            _context.SaveChanges();
            return Ok();
        }
    }
}
