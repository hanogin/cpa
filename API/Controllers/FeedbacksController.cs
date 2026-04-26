using API.Dal.Context;
using API.Dal.Entities;
using API.Dal.MnagmentEntities;
using API.Dtos;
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
    public class FeedbacksController : BaseController
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public FeedbacksController(
            IUserService userService,
            CpaContext cpaContext,
            ClientService clientService,
            IMapper mapper,
            ILogger logger)
        {
            _userService = userService;
            _logger = logger;
            _context = cpaContext;
            _clientService = clientService;
            _mapper = mapper;
        }


        // GET: api/<DeedbeksController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<DeedbeksController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<DeedbeksController>
        [HttpPost]
        public void Post([FromBody] FeedbekCreateReq value)
        {
            AppFeedback create = new AppFeedback
            {
                FeedbackText = value.FeedbackText,
                FeedbackTypeId = value.FeedbackTypeId,
                ScreenTypeId = value.ScreenTypeId,  
                UserId = CurrentUserId,
                Rating = value.Rating
            };

            _context.AppFeedbacks.Add(create);
            _context.SaveChanges();
        }

        // PUT api/<DeedbeksController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<DeedbeksController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
