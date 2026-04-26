using API.Dal.Context;
using API.Dal.Entities;
using API.Dtos.Authenticate;
using API.Helper;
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
    public class UsersController : BaseController
    {
        private IUserService _userService;
        private readonly ILogger _logger;


        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public UsersController(
            IUserService userService,
            CpaContext context,
            ClientService clientService,
            IMapper mapper,
            ILogger logger)
        {
            _userService = userService;
            _logger = logger;
            _context = context;
            _mapper = mapper;
        }



        [AllowAnonymous]
        [HttpPost("authenticate")]
        public IActionResult Authenticate(AuthenticateRequest model)
        {
            //_logger.Debug("ss");
            AuthenticateResponse? response = _userService.Authenticate(model);

            if (response == null)
                return BadRequest(new { message = "Username or password is incorrect" });

            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var userRes = _context.AppUsers.Where(x => x.IsActive).ToList();

            return Ok(userRes);
        }

        [HttpPost]
        public IActionResult Post([FromBody] UserCreateReq value)
        {
            var isEmailExist = _context.AppUsers.Any(x => x.EmailAddress.ToLower() == value.EmailAddress.ToLower());

            if (CurrentUser.UserRoleId != (int)UserRole.Admin || isEmailExist)
            {
                return BadRequest();
            }

            var user = new AppUser
            {
                FirstName = value.FirstName,
                LastName = value.LastName,
                Phone = value.Phone,
                EmailAddress = value.EmailAddress,
                Password = value.Password,
                IsSms = value.IsSms,
                IsActive = value.IsActive,
                Address = value.Address,
                UserRoleId = value.UserRoleId,

                // Default
                PasswordModifyDateTime = DateTime.Now,
                InsertedDateTime = DateTime.Now,
                InsertedByUserId = CurrentUserId,
            };

            _context.AppUsers.Add(user);
            _context.SaveChanges();

            return Ok();
        }

        //[Authorize]
        [HttpPut("{id}")]
        public IActionResult Put(int id, UserUpdateReq value)
        {
            // Default
            if (id != value.UserId)
            {
                return BadRequest();
            }

            var entity = _context.AppUsers
                                 .Where(x => x.UserId == value.UserId && !x.DeletedDateTime.HasValue)
                                 .FirstOrDefault();

            if (entity == null)
            {
                return NotFound();
            }

            entity.FirstName = value.FirstName;
            entity.LastName = value.LastName;
            entity.EmailAddress = value.EmailAddress;
            entity.Password = value.Password;
            entity.Phone = value.Phone;
            entity.IsActive = value.IsActive;
            entity.IsSms = value.IsSms;
            entity.Address = value.Address;
            entity.UserRoleId = value.UserRoleId;

            // Default
            entity.UpdateByUserId = CurrentUserId;
            entity.UpdateDateTime = DateTime.Now;

            _context.SaveChanges();

            return Ok();
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var entity = _context.AppUsers.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.IsActive = Convert.ToBoolean((int)UserStatus.InActive);

            _context.SaveChanges();

            return Ok();
        }


        //[Authorize]
        //[HttpGet("role")]
        //public ActionResult<List<TCodeDTO>> GetRole()
        //{
        //    return Ok(_userService.GetUserRole());
        //}
    }
}
