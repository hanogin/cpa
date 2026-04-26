using Amazon.S3;
using Api.Dtos;
using API.Dal.Context;
using API.Dal.Context.Interface;
using API.Dal.Entities;
using API.Dtos;
using API.Dtos.ClientMontlyReportsComment;
using API.Dtos.Comment;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : BaseController
    {
        private readonly SpRequestService _spRequestService;

        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;
        private readonly IDapperBaseRepository _conDapper;

        private readonly IMapper _mapper;

        private readonly string[] ExcludedExtensions = { ".exe", ".dll", ".bat", ".cmd", ".msi", ".zip", ".rar", ".7z", ".gz", ".tar" };

        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

        private IAmazonS3 s3Client;



        public CommentController(
            SpRequestService spRequestService,
            IUserService userService,
            CpaContext context,
            ClientService clientService,
            IDapperBaseRepository conDapper,
            IMapper mapper,
            ILogger logger)
        {
            _userService = userService;
            _logger = logger;
            _context = context;
            _clientService = clientService;
            _mapper = mapper;
            _conDapper = conDapper;

            _spRequestService = spRequestService;

        }

        //[HttpGet("client")]
        //public ActionResult<List<ClientCommentRes>> GetAllCommentType(int clientId, int commentTypeId)
        //{
        //    List<ClientCommentRes> res = _context.AppComments
        //        .Where(x => x.ClientId == clientId && x.CommentTypeId == commentTypeId)
        //        .Select(x => new ClientCommentRes
        //        {
        //            ExposedCommentId = x.ExposedCommentId,
        //            CommentTypeId = x.CommentTypeId,
        //            Comment = x.Comment,
        //            IsPinToTop = x.IsPinToTop,
        //            CreatedAt = x.CreatedAt,
        //            UpdateAt = x.UpdateAt,
        //            CreatedBy = x.CreatedByNavigation.LastName + " " + x.CreatedByNavigation.FirstName,
        //            UpdateBy = x.UpdateByNavigation.LastName + " " + x.UpdateByNavigation.FirstName
        //        })
        //        .ToList();

        //    return Ok(res);
        //}

        //[HttpPost("client")]
        //public IActionResult CreateClientComment(ClientCommentsCreateReq value)
        //{
        //    var comment = new AppComment
        //    {
        //        CreatedBy = CurrentUserId,
        //        Comment = value.Comment,
        //        ClientId = value.ClientId,
        //        CommentTypeId = (int)value.CommentTypeId,
        //        IsPinToTop = false,

        //        CreatedAt = DateTime.Now,
        //        ExposedCommentId = Guid.NewGuid()
        //    };

        //    _context.AppComments.Add(comment);
        //    _context.SaveChanges();

        //    return Ok();
        //}

        //[HttpPut("client")]
        //public IActionResult UpdateClientComment(ClientCommentsUpdateReq value)
        //{
        //    var entity = _context.AppComments.Where(x => x.ExposedCommentId == value.ExposedCommentId).FirstOrDefault();
        //    // check if null
        //    if (entity is null)
        //    {
        //        return BadRequest();
        //    }

        //    var comment = new AppComment
        //    {
        //        UpdateBy = CurrentUserId,
        //        Comment = value.Comment,

        //        UpdateAt = DateTime.Now,
        //    };

        //    _context.SaveChanges();

        //    return Ok();
        //}
    }
}
