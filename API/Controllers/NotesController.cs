using API.Dal.Context;
using API.Dal.Entities;
using API.Dtos.Note;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers.Office
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : BaseController
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public NotesController(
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

        #region Note

        [HttpGet]
        public IActionResult Get()
        {
            var res = _context.AppNotes.Select(x => new NoteRes
            {
                NoteId = x.NoteId,
                ClientId = x.ClientId,
                ClientFull = x.Client.Name,
                UserId = x.UserId,
                UserFull = x.User.LastName + " " + x.User.FirstName,
                Title = x.Title,
                Body = x.Body,
                IsCheckbox = x.IsCheckbox,
                CreatedAt = DateTime.Now,
                DueDate = x.DueDate,
                CreatedBy = x.UpdatedByNavigation.LastName + " " + x.UpdatedByNavigation.FirstName,
                Checkboxes = x.AppNoteCheckboxes.Select(todo => new CheckboxResReq
                {
                    NoteCheckboxId = todo.NoteCheckboxId,
                    NoteId = todo.Note.NoteId,
                    Body = todo.Body,
                    IsDone = todo.IsDone,
                    CreatedAt = todo.CreatedAt,
                    UpdatedAt = todo.UpdatedAt,
                }).ToList(),
            });

            return Ok(res);
        }


        [HttpPost]
        public IActionResult CreateNote(NoteCreatedReq request)
        {
            var entity = new AppNote()
            {
                ClientId = request.ClientId,
                UserId = request.UserId,
                Title = request.Title,
                DueDate = request.DueDate,
                Body = request.Body,
                GeneralTaskId = request.GeneralTaskId,
                IsCheckbox = request.IsCheckbox,

                CreatedBy = CurrentUserId
            };


            if (request.IsCheckbox)
            {
                List<AppNoteCheckbox> todos = request.Checkboxes.Select(x => new AppNoteCheckbox
                {
                    Body = x,
                    CreatedBy = CurrentUserId
                }).ToList();

                entity.AppNoteCheckboxes.AddRange(todos);
            }

            _context.AppNotes.Add(entity);

            _context.SaveChanges();

            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateNote(int id, NoteUpdateReq request)
        {
            if (id != request.NoteId)
            {
                return BadRequest();
            }

            var entity = _context.AppNotes.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.ClientId = request.ClientId;
            entity.Title = request.Title;
            entity.DueDate = request.DueDate;
            entity.Body = request.Body;
            entity.GeneralTaskId = request.GeneralTaskId;
            entity.UserId = request.UserId;

            entity.UpdatedBy = CurrentUserId;
            entity.UpdatedAt = DateTime.Now;

            //if (request.IsCheckbox)
            //{
            //    if (request.Checkbox.HasElements())
            //    {
            //        _context.AppNoteCheckboxes.Where(x => x.NoteId == request.NoteId).ExecuteDelete();

            //        request.Checkbox.Select(x => new AppNoteCheckbox
            //        {
            //            Body = x.
            //        })
            //    }
            //}

            _context.SaveChanges();

            return Ok();
        }


        [HttpDelete("{noteId}")]
        public IActionResult DeleteNote(int noteId)
        {
            var hasRow = _context.AppNotes.Any(x => x.NoteId == noteId);

            if (!hasRow)
            {
                return NotFound();
            }

            var rowNumber = _context.AppNotes.Where(x => x.NoteId == noteId).ExecuteDelete();

            return Ok();
        }

        #endregion


        #region Checkbox

        [HttpPost("checkbox")]
        public IActionResult CreateCheckboxItem(CheckboxCreateReq request)
        {
            var entity = new AppNoteCheckbox()
            {
                NoteId = request.NoteId,
                Body = request.Body,

                CreatedBy = CurrentUserId
            };

            _context.AppNoteCheckboxes.Add(entity);

            _context.SaveChanges();

            return Ok();
        }

        [HttpPut("checkbox/{id}")]
        public IActionResult CreateCheckboxItem(int id, CheckboxUpdateReq request)
        {
            if (id != request.NoteCheckboxId)
            {
                return BadRequest();
            }

            var entity = _context.AppNoteCheckboxes.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.Body = request.Body;
            entity.IsDone = request.IsDone;

            entity.UpdatedBy = CurrentUserId;
            entity.UpdatedAt = DateTime.Now;

            _context.SaveChanges();

            return Ok();
        }

        [HttpDelete("checkbox/{noteCheckboId}")]
        public IActionResult DeleteTodoItem(int noteCheckboId)
        {
            var hasRow = _context.AppNoteCheckboxes.Any(x => x.NoteCheckboxId == noteCheckboId);

            if (!hasRow)
            {
                return NotFound();
            }

            _context.AppNoteCheckboxes.Where(x => x.NoteCheckboxId == noteCheckboId).ExecuteDelete();

            return Ok();
        }
        #endregion
    }
}
