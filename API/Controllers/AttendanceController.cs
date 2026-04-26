using Api.Dtos.Attendance;
using API.Dal.Context;
using API.Dal.Entities;
using API.Helper.Util;
using API.Service;
using API.Service.Interface;
using AutoMapper;
using EmergencyOutSystem.API.Enum;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using ILogger = Serilog.ILogger;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers.Office
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : BaseController
    {
        private IUserService _userService;
        private ClientService _clientService;

        private readonly ILogger _logger;
        private readonly CpaContext _context;

        private readonly IMapper _mapper;
        public AttendanceController(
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
        public IActionResult Get([FromQuery] AttendanceSearchReq? attendanceSearchReq)
        {

            // check if attendanceSearchReq.userId not equal to currentIdId
            if(attendanceSearchReq?.UserId != CurrentUserId && CurrentUser.UserRoleId  != (int)(UserRole.Admin))
            {
                return BadRequest();
            }


            var resQuery = _context.AppUserAttendances.AsQueryable();

            if (attendanceSearchReq != null)
            {
                resQuery = resQuery.Where(x =>
                    // Date range check - From date
                    (!attendanceSearchReq.FromDate.HasValue || x.Date >= attendanceSearchReq.FromDate.Value)
                    // Date range check - To date
                    && (!attendanceSearchReq.ToDate.HasValue || x.Date <= attendanceSearchReq.ToDate.Value)
                    // User ID check - Either specified user or current user
                    && (attendanceSearchReq.UserId.HasValue
                        ? attendanceSearchReq.UserId.Value == x.UserId
                        : x.UserId == CurrentUserId)
                );
            }

            var res = resQuery
                .OrderByDescending(x => x.InsertedAtDateTime) // Add this line to order by CreateDate in descending order
                .Select(x => new UserAttendanceRes
                {
                    UserAttendanceId = x.UserAttendanceId,
                    GeneralTaskId = x.GeneralTaskId,
                    UserId = x.UserId,
                    UserFullName = x.User.LastName + " " + x.User.FirstName,
                    ClientId = x.ClientId,
                    ClientName = x.Client.Name,
                    Date = x.Date,
                    DayName = GlobalUtil.GetDayName(x.Date.DayOfWeek, "heb"),
                    StartTime = x.StartTime.ToString("HH:mm"),
                    EndTime = x.EndTime.HasValue ? x.EndTime.Value.ToString("HH:mm") : "",
                    HourSum = (x.EndTime.HasValue ? (x.EndTime - x.StartTime).Value.ToString().Substring(0, 5) : "0:00"),
                    GeneralTaskDesc = x.GeneralTask.GeneralTaskDesc,
                    Comment = x.Comment,
                    IsManuallyUpdated = x.IsManuallyUpdated,
                })
            .ToList();

            return Ok(res);
        }


        ///// <summary>
        ///// CHeck if there is active attendence
        ///// </summary>
        ///// <returns>true/false</returns>
        //[HttpGet]
        //public IActionResult GetIsActive()
        //{
        //    var res = _context.AppUserAttendances
        //        .Any(x => x.Date == DateOnly.FromDateTime(DateTime.Now) && !x.EndTime.HasValue);

        //    return Ok(res);
        //}

        [HttpPut("{id}")]
        public IActionResult Put(int id, UserAttendanceUpdateReq value)
        {
            if (id != value.UserAttendanceId)
            {
                return BadRequest();
            }

            var entity = _context.AppUserAttendances.Find(id);


            if (entity == null)
            {
                return NotFound();
            }

            if (value.StartTime >= value.EndTime)
            {
                return BadRequest("Start time cannot be after or equal to end time.");
            }

            // Check if the shift is in the future
            DateTime currentDateTime = DateTime.Now;
            DateTime shiftStartDateTime = value.Date.ToDateTime(value.StartTime);
            DateTime shiftEndDateTime = value.Date.ToDateTime(value.EndTime);

            //if (shiftStartDateTime > currentDateTime || shiftEndDateTime > currentDateTime)
            //{
            //    return BadRequest("Cannot modify future shifts.");
            //}

            var overlapExists = _context.AppUserAttendances.Any(x =>
                x.UserId == value.UserId &&
                x.UserAttendanceId != id &&
                x.Date == value.Date &&
                ((x.StartTime < value.EndTime && x.EndTime > value.StartTime) ||
                (x.StartTime < value.StartTime && x.EndTime > value.EndTime) ||
                (x.StartTime > value.StartTime && x.EndTime < value.EndTime)));

            if (overlapExists)
            {
                return BadRequest("Shift times overlap with another shift.");
            }

            entity.UserId = value.UserId;
            entity.ClientId = value.ClientId;
            entity.GeneralTaskId = value.GeneralTaskId;
            entity.Date = value.Date;
            entity.StartTime = value.StartTime;
            entity.EndTime = value.EndTime;
            entity.Comment = value.Comment;

            // Default
            entity.InsertedByUserId = CurrentUserId;
            entity.InsertedAtDateTime = DateTime.Now;
            entity.IsManuallyUpdated = true;

            _context.SaveChanges();

            return Ok();
        }

        [HttpPost]
        public IActionResult PostStart(UserAttendanceCreateReq val)
        {
            var entity = new AppUserAttendance()
            {
                UserId = CurrentUserId,
                ClientId = val.ClientId,
                GeneralTaskId = val.GeneralTaskId,
                Date = val.Date.HasValue ? val.Date.Value : DateOnly.FromDateTime(DateTime.Now),
                StartTime = TimeOnly.FromDateTime(DateTime.Now),
                Comment = val.Comment,


                // Default
                InsertedByUserId = CurrentUserId,
                InsertedAtDateTime = DateTime.Now,
            };

            _context.AppUserAttendances.Add(entity);
            _context.SaveChanges();

            return Ok();
        }

        [HttpPut("end")]
        public IActionResult PutEnd()
        {
            List<AppUserAttendance>? entities = null;

            AppUserAttendance entity;

            var curentUser = _context.AppUsers.Find(CurrentUserId);
            if (curentUser == null) return BadRequest();

            if (CurrentUser.UserRoleId == (int)UserRole.Employy)
            {
                // Regular employee
                // Get te row with empty end time and the perosn inserted same as the one make this req
                entities = _context.AppUserAttendances
                                     .Where(x => (!x.EndTime.HasValue)
                                                   && CurrentUserId == x.InsertedByUserId)
                                   .ToList();
            }

            // If admin then get the row with no end time no matter wich user started it.
            if (CurrentUser.UserRoleId == (int)UserRole.Admin)
            {
                entities = _context.AppUserAttendances
                                     .Where(x => (!x.EndTime.HasValue && x.UserId == CurrentUserId))
                                     .ToList();
            }

            if (entities == null || entities.Count > 1)
            {
                return BadRequest();
            }

            entity = entities.First();

            entity.EndTime = TimeOnly.FromDateTime(DateTime.Now);

            // Default
            entity.UpdateByUserId = CurrentUserId;
            entity.UpdateAtDateTime = DateTime.Now;

            _context.SaveChanges();

            return Ok();
        }


        [HttpDelete("{userAttendanceId}")]
        public IActionResult DeleteClientBank(int userAttendanceId)
        {
            var hasRow = _context.AppUserAttendances.Any(x => x.UserAttendanceId == userAttendanceId);

            if (!hasRow)
            {
                return NotFound();
            }

            var rowNumber = _context.AppUserAttendances.Where(x => x.UserAttendanceId == userAttendanceId).ExecuteDelete();

            return Ok();
        }

        [HttpGet("export")]
        public IActionResult ExportToExcel()
        {
            // Only allow managers/admins to export
            if (CurrentUser.UserRoleId != (int)UserRole.Admin)
            {
                return Forbid();
            }
            // Query all attendance data with related entities
            var attendanceData = _context.AppUserAttendances
                .Include(x => x.Client)
                .Include(x => x.GeneralTask)
                .Include(x => x.User)
                .OrderByDescending(x => x.InsertedAtDateTime)
                .ToList();
            // Create Excel file using EPPlus
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Attendance");
                // Add headers
                worksheet.Cells[1, 1].Value = "שם מלא עובד";
                worksheet.Cells[1, 2].Value = "שם מלא לקוח";
                worksheet.Cells[1, 3].Value = "תיאור משימה";
                worksheet.Cells[1, 4].Value = "תאריך";
                worksheet.Cells[1, 5].Value = "שעת התחלה";
                worksheet.Cells[1, 6].Value = "שעת סיום";
                worksheet.Cells[1, 7].Value = "תאריך הוספה";
                // Style headers
                using (var range = worksheet.Cells[1, 1, 1, 7])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }
                // Add data rows
                int row = 2;
                foreach (var item in attendanceData)
                {
                    // Combine first and last name for full user name
                    var userFullName = $"{item.User?.FirstName ?? ""} {item.User?.LastName ?? ""}".Trim();
                    worksheet.Cells[row, 1].Value = userFullName;
                    worksheet.Cells[row, 2].Value = item.Client?.Name ?? "";
                    worksheet.Cells[row, 3].Value = item.GeneralTask?.GeneralTaskDesc ?? "";
                    worksheet.Cells[row, 4].Value = item.Date.ToString("yyyy-MM-dd");
                    worksheet.Cells[row, 5].Value = item.StartTime.ToString("HH:mm");
                    worksheet.Cells[row, 6].Value = item.EndTime.HasValue ? item.EndTime.Value.ToString("HH:mm") : "";
                    worksheet.Cells[row, 7].Value = item.InsertedAtDateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    row++;
                }
                // Auto-fit columns
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                // Generate file
                var excelBytes = package.GetAsByteArray();
                var fileName = $"Attendance_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }
    }
}
