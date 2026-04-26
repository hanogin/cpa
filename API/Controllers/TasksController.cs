using Api.Dtos;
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
    public class TasksController : ControllerBase
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public TasksController(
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
            var res = _context.AppTasks.Select(x => new TaskRes
            {
                TaskId = x.TaskId,
                ClientId = x.ClientId,
                ClientFullName = x.Client.Name,
                Body = x.Body,
                Subject = x.Subject,
                CreateDate = x.CreateDate,
                EndDate = x.EndDate,
                OpenBuUser = x.OpenByUser.LastName + " " + x.OpenByUser.FirstName,
                //DueDate = x.DueDate,
                //StartDate = x.StartDate,
                IsDelete = x.IsDelete
            }).ToList();

            return Ok(res);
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
            entity.TaskStatusId = value.TaskStatusId;

            //if(value.)
            _context.SaveChanges();

            return Ok();
        }


        [HttpPost]
        public IActionResult CreateTask(TaskCreateReq value)
        {
            var entity = new AppTask
            {
                ClientId = value.ClientId,
                OpenByUserId = value.OpenByUserId,
                //StartDate = value.StartDate,
                //DueDate = value.DueDate,
                Subject = value.Subject,
                Body = value.Body,

                IsDelete = false,
                CreateDate = DateTime.Now,
                TaskStatusId = (int)TaskStatusEnum.Active
            };

            _context.AppTasks.Add(entity);
            _context.SaveChanges();
            return Ok();
        }


        [HttpDelete("{taskId}")]
        public IActionResult DeleteClientBank(int taskId)
        {
            var entity = _context.AppTasks.Where(x => x.TaskId == taskId).First();

            _context.AppTasks.Remove(entity);
            _context.SaveChanges();
            return Ok();
        }


        [HttpGet("parent/{parentId}")]
        public IActionResult GetAllByParent(int parentId)
        {
            var res = _context.AppTasks
                .Where(x => x.ParentTaskId.HasValue && x.ParentTaskId.Value == parentId)
                .Select(x => new TaskRes
                {
                    TaskId = x.TaskId,
                    ClientId = x.ClientId,
                    ClientFullName = x.Client.Name,
                    Body = x.Body,
                    Subject = x.Subject,
                    CreateDate = x.CreateDate,
                    EndDate = x.EndDate,
                    //DueDate = x.DueDate,
                    //StartDate = x.StartDate,
                    IsDelete = x.IsDelete
                })
                .ToList();

            return Ok(res);
        }
    }
}
