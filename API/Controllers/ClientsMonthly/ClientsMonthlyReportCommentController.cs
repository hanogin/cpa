using Amazon.S3;
using Api.Dtos;
using API.Dal.Context;
using API.Dal.Context.Interface;
using API.Dal.Entities;
using API.Dtos.ClientMontlyReportsComment;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers.ClientsMonthly
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsMonthlyReportCommentController : BaseController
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



        public ClientsMonthlyReportCommentController(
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




        /// <summary>
        /// Get list of comment type for the generic tab comp, all componenet type and thir comment
        /// </summary>
        /// <param name="reportMonth"></param>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("commentType")]
        public IActionResult GetAllCommentType(DateOnly reportMonth, int clientId)
        {
            var commentTypesWithComments = _context.TMonthlyReportCommentTypes
                   .Include(ct => ct.AppClientMontlyReportComments)
             .Select(ct => new GenericCommentTypeRes
             {
                 CommentTypeId = ct.MonthlyReportCommentTypeId,
                 CommentTypeDesc = ct.MonthlyReportCommentTypeDesc,
                 Comments = ct.AppClientMontlyReportComments.Select(c => new ClientMontlyReportCommentsRes
                 {
                     ClientMontlyReportCommentId = c.ClientMontlyReportCommentId,
                     ClientMonthlyReportId = c.ClientMonthlyReportId,
                     CommentTypeId = c.CommentTypeId,
                     Comment = c.Comment,
                     IsPinToTop = c.IsPinToTop,
                     InsertedDateTime = c.InsertedDateTime,
                     UpdateDateTime = c.UpdateDateTime,
                     InsertedByUser = c.InsertedByUser.LastName + " " + c.InsertedByUser.FirstName,
                     UpdateByUser = c.UpdateByUser.LastName + " " + c.UpdateByUser.FirstName
                 }).ToList()
             }).ToList();

            return Ok(commentTypesWithComments);
        }


        [HttpGet]
        public IActionResult GetCommentBy(DateOnly reportMonth, int clientId)
        {
            var monthlyReportsWithComments = _context.AppClientMonthlyReports
                .Where(x => x.ReportDate == reportMonth && x.ClientId == clientId)
                .SelectMany(x => x.AppClientMontlyReportComments
                .Where(x => !x.ParentId.HasValue)
                    .Select(comment => new ClientMontlyReportCommentsRes
                    {
                        ClientMontlyReportCommentId = comment.ClientMontlyReportCommentId,
                        Comment = comment.Comment,
                        IsPinToTop = comment.IsPinToTop,
                        InsertedDateTime = comment.InsertedDateTime,
                        UpdateDateTime = comment.UpdateDateTime,
                        UpdateByUser = comment.UpdateByUser != null ? comment.UpdateByUser.LastName + " " + comment.UpdateByUser.FirstName : null,
                        InsertedByUser = comment.InsertedByUser.LastName + " " + comment.InsertedByUser.FirstName,
                        Files = comment.AppClientMontlyReportCommentFiles.Select(x => new FileRes { FileId = x.FileId, FileName = x.File.FileName }).ToList(),
                        ChildComments = _context.AppClientMontlyReportComments.Where(x => x.ParentId == comment.ClientMontlyReportCommentId).Select(x => new ClientMontlyReportCommentsRes
                        {
                            ClientMontlyReportCommentId = x.ClientMontlyReportCommentId,
                            Comment = x.Comment,
                            IsPinToTop = x.IsPinToTop,
                            InsertedDateTime = x.InsertedDateTime,
                            UpdateDateTime = x.UpdateDateTime,
                            UpdateByUser = x.UpdateByUser != null ? comment.UpdateByUser.LastName + " " + comment.UpdateByUser.FirstName : null,
                            InsertedByUser = x.InsertedByUser.LastName + " " + comment.InsertedByUser.FirstName,
                            Files = x.AppClientMontlyReportCommentFiles.Select(x => new FileRes { FileId = x.FileId, FileName = x.File.FileName }).ToList(),
                        }).ToList()
                    })
                )
                .ToList();


            monthlyReportsWithComments = monthlyReportsWithComments.OrderByDescending(comment => comment.IsPinToTop)
                    .ThenByDescending(comment => comment.InsertedDateTime).ToList();
            return Ok(monthlyReportsWithComments);
        }

        [HttpPost]
        public IActionResult PostComment(ClientMontlyReportCommentsCreateReq value)
        {
            // Insert new comment:
            // Check if row of given monthly report date and client d is exist
            // If exist get the id and insert the comment with the fk
            // If not exists insert empty row and then insert row for history table and then the comment


            AppClientMonthlyReport newMonthlyReport = new AppClientMonthlyReport();

            // Check if exist in montly report by clientId and reportMonth
            var entity = _context.AppClientMonthlyReports
                .Where(x => x.ClientId == value.ClientId && x.ReportDate == value.ReportDate)
                .FirstOrDefault();

            // if not - insert empty and get the id
            // And insert history row
            if (entity == null)
            {
                newMonthlyReport.ClientId = value.ClientId;
                newMonthlyReport.ReportDate = value.ReportDate;
                newMonthlyReport.InsertedByUserId = CurrentUserId;

                _context.AppClientMonthlyReports.Add(newMonthlyReport);

                _context.SaveChanges(); // Save to get the generated ID

                entity = newMonthlyReport; // Update the entity reference
            }

            AppClientMontlyReportComment comment = new AppClientMontlyReportComment
            {
                ClientMonthlyReportId = entity.ClientMonthlyReportId,
                Comment = value.Comment,
                CommentTypeId = (int)value.CommentTypeId,
                IsPinToTop = false,
                InsertedDateTime = DateTime.Now,
                InsertedByUserId = CurrentUserId
            };

            entity.AppClientMontlyReportComments.Add(comment);

            List<AppFile> files = new List<AppFile>();
            // Prepare files 
            foreach (var item in value.Files)
            {
                AppFile currFile = new AppFile
                {
                    ClientId = value.ClientId,
                    File = Convert.FromBase64String(item.FileAsBase),
                    FileName = item.FileName,
                    FileType = item.FileType,
                    FileSize = item.FileAsBase.Length,
                    FilePath = "",
                    InsertedDateTime = DateTime.Now,
                    InsertedByUserId = CurrentUserId,
                };

                files.Add(currFile);
            }
            _context.AppFiles.AddRange(files);

            _context.SaveChanges();

            List<AppClientMontlyReportCommentFile> commentFiles = new List<AppClientMontlyReportCommentFile>();

            foreach (var item in files)
            {
                AppClientMontlyReportCommentFile currCommentFile = new AppClientMontlyReportCommentFile
                {
                    ClientMontlyReportCommentId = comment.ClientMontlyReportCommentId,
                    FileId = item.FileId,
                };

                commentFiles.Add(currCommentFile);
            }

            _context.AppClientMontlyReportCommentFiles.AddRange(commentFiles);

            _context.SaveChanges();

            return Ok();
        }


        [HttpPost("child")]
        public IActionResult PostChildComment(ClientMontlyReportCommentsChildCreateReq value)
        {
            // Insert new comment:
            // Check if row of given monthly report date and client d is exist
            // If exist get the id and insert the comment with the fk
            // If not exists insert empty row and then insert row for history table and then the comment


            //AppClientMonthlyReport newMonthlyReport = new AppClientMonthlyReport();

            //// Check if exist in montly report by clientId and reportMonth
            var entity = _context.AppClientMonthlyReports
                .Where(x => x.ClientId == value.ClientId && x.ReportDate == value.ReportDate)
                .FirstOrDefault();

            //// if not - insert empty and get the id
            //// And insert history row
            //if (entity == null)
            //{
            //    newMonthlyReport.ClientId = value.ClientId;
            //    newMonthlyReport.ReportDate = value.ReportDate;

            //    newMonthlyReport.InsertedByUserId = CurrentUserId;

            //    _context.AppClientMonthlyReports.Add(newMonthlyReport);
            //}

            AppClientMontlyReportComment comment = new AppClientMontlyReportComment
            {
                ClientMonthlyReportId = entity.ClientMonthlyReportId,

                ParentId = value.ParentId,
                Comment = value.Comment,
                CommentTypeId = (int)value.CommentTypeId,
                IsPinToTop = false,
                InsertedDateTime = DateTime.Now,
                InsertedByUserId = CurrentUserId
            };

            _context.AppClientMontlyReportComments.Add(comment);
            _context.SaveChanges();

            //List<AppFile> files = new List<AppFile>();
            //// Prepare files 
            //foreach (var item in value.Files)
            //{
            //    AppFile currFile = new AppFile
            //    {
            //        ClientId = value.ClientId,
            //        File = Convert.FromBase64String(item.FileAsBase),
            //        FileName = item.FileName,
            //        FileType = item.FileType,
            //        FileSize = item.FileAsBase.Length,
            //        FilePath = "",
            //        InsertedDateTime = DateTime.Now,
            //        InsertedByUserId = CurrentUserId,
            //    };

            //    files.Add(currFile);
            //}
            //_context.AppFiles.AddRange(files);

            //_context.SaveChanges();

            //List<AppClientMontlyReportCommentFile> commentFiles = new List<AppClientMontlyReportCommentFile>();

            //foreach (var item in files)
            //{
            //    AppClientMontlyReportCommentFile currCommentFile = new AppClientMontlyReportCommentFile
            //    {
            //        ClientMontlyReportCommentId = comment.ClientMontlyReportCommentId,
            //        FileId = item.FileId,
            //    };

            //    commentFiles.Add(currCommentFile);
            //}

            //_context.AppClientMontlyReportCommentFiles.AddRange(commentFiles);

            //_context.SaveChanges();

            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult PutComment(int id, ClientMontlyReportCommentsUpdateReq value)
        {
            if (id != value.ClientMontlyReportCommentId)
            {
                return BadRequest();
            }

            var entity = _context.AppClientMontlyReportComments.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.Comment = value.Comment;

            entity.UpdateDateTime = DateTime.Now;
            entity.UpdateByUserId = CurrentUserId;

            var parentReportMonth = _context.AppClientMonthlyReports.Where(x => x.ClientMonthlyReportId == entity.ClientMonthlyReportId).FirstOrDefault();
            if (parentReportMonth == null)
            {
                return BadRequest("THe row is nopt exist, maby was delete by other user");
            }

            List<AppFile> files = new List<AppFile>();
            // Prepare files 
            foreach (var item in value.Files)
            {
                AppFile currFile = new AppFile
                {
                    ClientId = parentReportMonth.ClientId,
                    File = Convert.FromBase64String(item.FileAsBase),
                    FileName = item.FileName,
                    FileType = item.FileType,
                    FileSize = item.FileAsBase.Length,
                    FilePath = "",
                    InsertedDateTime = DateTime.Now,
                    InsertedByUserId = CurrentUserId,
                };

                files.Add(currFile);
            }
            _context.AppFiles.AddRange(files);

            _context.SaveChanges();

            List<AppClientMontlyReportCommentFile> commentFiles = new List<AppClientMontlyReportCommentFile>();

            foreach (var item in files)
            {
                AppClientMontlyReportCommentFile currCommentFile = new AppClientMontlyReportCommentFile
                {
                    ClientMontlyReportCommentId = entity.ClientMontlyReportCommentId,
                    FileId = item.FileId,
                };

                commentFiles.Add(currCommentFile);
            }

            _context.AppClientMontlyReportCommentFiles.AddRange(commentFiles);

            _context.SaveChanges();

            return Ok();
        }


        [HttpPut("pinToTop/{id}")]
        public IActionResult PutPinToTop(int id)
        {
            // Update current comment 
            var entity = _context.AppClientMontlyReportComments.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.IsPinToTop = true;

            entity.UpdateDateTime = DateTime.Now;
            entity.UpdateByUserId = CurrentUserId;

            _context.SaveChanges();

            // Set all other comment IsPinToTop - false
            string sql = "UPDATE App_ClientMontlyReportComment SET IsPinToTop = @IsPinToTop WHERE ClientMonthlyReportId = @ClientMonthlyReportId AND ClientMontlyReportCommentId <> @ClientMontlyReportCommentId";
            _context.Database.ExecuteSqlRaw(sql,
                new SqlParameter("@IsPinToTop", false),
                new SqlParameter("@ClientMonthlyReportId", entity.ClientMonthlyReportId),
                new SqlParameter("@ClientMontlyReportCommentId", entity.ClientMontlyReportCommentId)
                );


            return Ok();
        }

        [HttpPut("unpinToTop/{id}")]
        public IActionResult PutUnPinToTp(int id)
        {
            // Update current comment 
            var entity = _context.AppClientMontlyReportComments.Find(id);

            if (entity == null)
            {
                return NotFound();
            }

            entity.IsPinToTop = false;

            entity.UpdateDateTime = DateTime.Now;
            entity.UpdateByUserId = CurrentUserId;

            _context.SaveChanges();

            return Ok();
        }

        [HttpDelete("{commentId}")]
        public IActionResult DeleteComment(int commentId)
        {
            // Check if this comment exist
            var entity = _context.AppClientMontlyReportComments.Find(commentId);

            if (entity == null)
            {
                return BadRequest();
            }

            //// Get all filesId exist under this comment for delete
            var fileIds = _context.AppClientMontlyReportCommentFiles.Where(f => f.ClientMontlyReportCommentId == commentId).Select(s => s.FileId).ToList();

            //// Delete all files from app file, all files that under this comment
            //_context.AppFiles.Where(x => fileIds.Contains(x.FileId)).ExecuteDelete();

            //// Delete the comment
            //_context.AppClientMontlyReportComments.Where(x => x.ClientMontlyReportCommentId == commentId).ExecuteDelete();

            // Delete all files at once
            var files = _context.AppFiles.Where(x => fileIds.Contains(x.FileId)).ToList();
            var clientMontlyReportCommentFiles = _context.AppClientMontlyReportCommentFiles.Where(f => f.ClientMontlyReportCommentId == commentId).ToList();
            var clientMontlyReportComments = _context.AppClientMontlyReportComments.Where(x => x.ClientMontlyReportCommentId == commentId).First();

            _context.AppClientMontlyReportComments.Where(b => b.ParentId == entity.ClientMontlyReportCommentId).ExecuteDelete();
            _context.AppClientMontlyReportCommentFiles.RemoveRange(clientMontlyReportCommentFiles); // AppClientMontlyReportCommentFiles
            _context.AppClientMontlyReportComments.Remove(clientMontlyReportComments); // AppClientMontlyReportComments

            _context.AppFiles.RemoveRange(files); // AppFile

            _context.SaveChanges();

            try
            {
                // TODO:  Delete files from cloud
            }
            catch (Exception)
            {
                // TODO: log that there is file in cloude that need to be delete
                throw;
            }

            return Ok();
        }

        #region Comments file

        #endregion

        [HttpDelete("file/{fileId}")]
        public IActionResult DeletFileFromComment(int fileId)
        {
            // delte from file
            _context.AppClientMontlyReportCommentFiles.Where(x => x.FileId == fileId).ExecuteDelete();
            _context.AppFiles.Where(b => b.FileId == fileId).ExecuteDelete();

            return Ok();
        }


        /// Files
        //[HttpPost]
        //[Route("upload")]
        //public async Task<IActionResult> Upload(IFormFile file)
        //{

        //    #region File validation

        //    if (file == null || file.Length == 0)
        //        return BadRequest("File is not selected or empty");

        //    if (file.Length > MaxFileSize)
        //        return BadRequest("File size exceeds the limit");

        //    var fileExtension = Path.GetExtension(file.FileName);
        //    if (ExcludedExtensions.Contains(fileExtension.ToLower()))
        //        return BadRequest("Executable files are not allowed");

        //    #endregion

        //    var fileName = Path.GetFileName(file.FileName);


        //    byte[] fileBytes;
        //    using (var memoryStream = new MemoryStream())
        //    {
        //        await file.CopyToAsync(memoryStream);
        //        fileBytes = memoryStream.ToArray();
        //        bool isVirus = await WinDefender.IsVirus(fileBytes);

        //        if (isVirus)
        //        {
        //            return BadRequest("File is infected");
        //        }
        //    }


        //    var accessKey = "a8e00e658f26a7cd84d99448988958fa";
        //    var secretKey = "09131a56c2534decb1a305816b061325e6c2ee248b5e59dac03594401d2ce177";
        //    var credentials = new BasicAWSCredentials(accessKey, secretKey);
        //    s3Client = new AmazonS3Client(credentials, new AmazonS3Config
        //    {
        //        ServiceURL = "https://3ddc9968cc6dd8dec20f256da1735794.r2.cloudflarestorage.com",
        //    });


        //    var response = await s3Client.ListBucketsAsync();

        //    foreach (var s3Bucket in response.Buckets)
        //    {
        //        Console.WriteLine("{0}", s3Bucket.BucketName);
        //    }

        //    // You can change the path as per your requirement
        //    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", fileName);

        //    using (var stream = new FileStream(filePath, FileMode.Create))
        //    {
        //        await file.CopyToAsync(stream);
        //    }

        //    return Ok("File uploaded successfully!");
        //}

        //[HttpDelete("file/{clientMontlyReportCommentFileId}")]
        //public IActionResult DeleteFile(int clientMontlyReportCommentFileId)
        //{
        //    // Check if this comment exist
        //    var entity = _context.AppClientMontlyReportCommentFiles.Find(clientMontlyReportCommentFileId);

        //    if (entity == null)
        //    {
        //        return BadRequest();
        //    }

        //    // Get the file from AppFile
        //    var files = _context.AppFiles.Where(x => x.FileId == entity.FileId).First();

        //    _context.AppFiles.RemoveRange(files); // AppFile
        //    _context.AppClientMontlyReportCommentFiles.Remove(entity); // AppClientMontlyReportCommentFiles

        //    _context.SaveChanges();

        //    return Ok();
        //}


        // Client report global file

        [HttpPost]
        [Route("globalFileUpload")]
        public async Task<IActionResult> GlobalFileUpload(List<IFormFile> files)
        {

            var reciveDateMonth = DateOnly.Parse(Request.Form["reportDate"]);
            var clientId = int.Parse(Request.Form["clientId"]);
            var comment = Request.Form["comment"].ToString();


            if (files == null || files.Count == 0)
            {
                return BadRequest("No files uploaded.");
            }

            // Insert new reportMonth for every client that do not have yet
            var sqlQuery = @"
                            INSERT INTO [dbo].[App_ClientMonthlyReport] (ClientId, ReportDate, InsertedByUserId) 
                            SELECT apClient.ClientId, {0}, {1}
                            FROM App_Client apClient
                            WHERE NOT EXISTS (
                                SELECT * 
                                FROM App_ClientMonthlyReport 
                                WHERE ClientId = apClient.ClientId 
                                AND ReportDate = {0}
                            )";
            _context.Database.ExecuteSqlRaw(sqlQuery, reciveDateMonth, CurrentUserId);

            // Get all report month for thair PK
            var clientMonthlyReportId = _context.AppClientMonthlyReports
                    .Where(report => report.ReportDate == reciveDateMonth && report.ClientId == clientId)
                    .First().ClientMonthlyReportId;


            // Insert the files

            List<AppFile> appFiles = new List<AppFile>();
            // Prepare files 
            foreach (var item in files)
            {
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    item.CopyTo(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }

                AppFile currFile = new AppFile
                {
                    ClientId = clientId,
                    File = fileBytes,
                    FileName = item.FileName,
                    FileType = item.ContentType,
                    FileSize = fileBytes.Length,
                    FilePath = "",
                    InsertedDateTime = DateTime.Now,
                    InsertedByUserId = CurrentUserId,
                };

                appFiles.Add(currFile);
            }
            _context.AppFiles.AddRange(appFiles);

            _context.SaveChanges();


            List<AppClientMontlyReportFile> clientReportFile = new List<AppClientMontlyReportFile>();

            foreach (var file in appFiles)
            {
                AppClientMontlyReportFile currentFile = new AppClientMontlyReportFile
                {
                    ClientMontlyReportId = clientMonthlyReportId,
                    FileId = file.FileId,
                    IsForSend = true,
                    Comment = comment
                };

                clientReportFile.Add(currentFile);
            }

            _context.AppClientMontlyReportFiles.AddRange(clientReportFile);
            _context.SaveChanges();



            return Ok();
        }


        [HttpGet]
        [Route("globalFileUpload")]
        public async Task<IActionResult> GetGlobalFile(DateOnly reportMonth, int clientId)
        {

            var clientMonthlyReportId = _context.AppClientMonthlyReports
             .Where(report => report.ReportDate == reportMonth && report.ClientId == clientId)
             .First().ClientMonthlyReportId;

            var res = _context.AppClientMontlyReportFiles
                .Where(x => x.ClientMontlyReportId == clientMonthlyReportId)
                .Select(x => new FileRes
                {
                    ClientMontlyReportFileId = x.ClientMontlyReportFileId,
                    FileId = x.FileId,
                    FileName = x.File.FileName,
                    IsForSend = x.IsForSend,
                    InsertedDateTime = x.File.InsertedDateTime,
                    InsertedBy = x.File.InsertedByUser.LastName + " " + x.File.InsertedByUser.FirstName,
                    Comment = x.Comment
                })
                .ToList();

            return Ok(res);
        }

        [HttpDelete]
        [Route("globalFileUpload/{clientMontlyReportFileId}")]
        public async Task<IActionResult> DelteGlobalFile(int clientMontlyReportFileId)
        {
            var entity = _context.AppClientMontlyReportFiles.Find(clientMontlyReportFileId);

            if (entity == null)
            {
                return BadRequest();
            }

            _context.AppClientMontlyReportFiles.Where(x => x.ClientMontlyReportFileId == clientMontlyReportFileId).ExecuteDelete();
            _context.AppFiles.Where(b => b.FileId == entity.FileId).ExecuteDelete();

            return Ok();
        }


        [HttpPut]
        [Route("file/isForSend/{fileId}")]
        public async Task<IActionResult> SetIsForSend(int fileId)
        {

            var clientMonthlyReportId = _context.AppClientMontlyReportFiles
             .Where(report => report.FileId == fileId)
             .First();

            clientMonthlyReportId.IsForSend = !clientMonthlyReportId.IsForSend;

            _context.SaveChanges();

            return Ok();
        }
    }
}
