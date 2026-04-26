using Api.Dtos;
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
    public class TaskDiscussionController : ControllerBase
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public TaskDiscussionController(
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


        [HttpGet("task/{taskId}")]
        public IActionResult GetAll(int taskId)
        {
            var task = _context.AppTasks
                .Where(x => x.TaskId == taskId)
                .Select(x => new TaskDiscussionRes
                {
                    TaskId = x.TaskId,
                    OpenBuUser = x.OpenByUser.LastName + " " + x.OpenByUser.FirstName,
                    Body = x.Body,
                    CreateDate = x.CreateDate,
                    Subject = x.Subject
                })
                .First();


            task.Discussion = _context.AppTaskDiscussions
                .Where(x => x.TaskId == taskId)
                .Select(x => new DiscussionRes
                {
                    TaskDiscussionId = x.TaskDiscussionId,
                    Body = x.Body,
                    CreateDate = x.CreateDate,
                    UserFullName = x.User.LastName + " " + x.User.FirstName,
                    Files = _context.AppDiscussionFiles
                                    .Where(x => x.TaskDiscussionId == taskId)
                                           .Select(x => new DiscussionFileRes
                                           {
                                               DiscussionFileId = x.DiscussionFileId,
                                               FileName = x.FileName
                                           })
                                           .ToList()
                })
                .ToList();

            return Ok(task);
        }

        [HttpPut]
        public IActionResult UpdateTask(TaskUpdateReq value)
        {
            //var eventsdata = _mapper.Map<AppTask>(value);

            var entity = _context.AppTasks.Where(x => x.TaskId == value.TaskId).First();

            //entity.StartDate = value.StartDate;
            //entity.EndDate = value.EndDate;
            //entity.DueDate = value.DueDate;
            entity.Body = value.Body;
            entity.Subject = value.Subject;

            entity.UpdateDate = DateTime.Now;

            //if(value.)
            _context.SaveChanges();

            return Ok();
        }


        [HttpPost]
        public IActionResult AddDissciation(DisscussionCreateReq value)
        {
            var entity = new AppTaskDiscussion
            {
                Body = value.Body,
                TaskId = value.TaskId,
                UserId = value.UserId,
                CreateDate = DateTime.Now,
            };

            _context.AppTaskDiscussions.Add(entity);
            _context.SaveChanges();
            return Ok();
        }

        [HttpPost("file")]
        public void PostFile([FromBody] TaskDiscussionFileCreateReq file)
        {
            var entity = new AppDiscussionFile
            {
                TaskDiscussionId = file.TaskId,
                File = Convert.FromBase64String(file.FileAsBase),
                CreateDate = DateTime.Now,
                FileName = file.FileName,
                FileType = file.FileType,
            };

            _context.AppDiscussionFiles.Add(entity);
            _context.SaveChanges();
        }


        [HttpDelete("{taskId}")]
        public IActionResult DeleteClientBank(int taskId)
        {
            var entity = _context.AppTasks.Where(x => x.TaskId == taskId).First();

            _context.AppTasks.Remove(entity);
            _context.SaveChanges();
            return Ok();
        }
    }
}
