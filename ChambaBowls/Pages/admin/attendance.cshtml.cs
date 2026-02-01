using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using System.IO;
using Microsoft.AspNetCore.Authorization;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")] // ✅ Only Admins can access
    public class attendanceModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public attendanceModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string? StatusFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? StartDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? EndDate { get; set; }

        public List<AttendanceLogView> AttendanceLogs { get; set; } = new();

        // Set cutoff times
        private readonly TimeSpan cutoffIn = new TimeSpan(10, 0, 0);   // 10:00 AM
        private readonly TimeSpan cutoffOut = new TimeSpan(20, 0, 0);  // 8:00 PM

        public async Task OnGetAsync()
        {
            var users = await _context.Users.ToListAsync();

            var query = _context.AttendanceLogs
                .Include(a => a.User)
                .AsQueryable();

            if (StartDate.HasValue)
                query = query.Where(a => a.Date >= StartDate.Value);

            if (EndDate.HasValue)
                query = query.Where(a => a.Date <= EndDate.Value);

            var records = await query.ToListAsync();

            // Dictionary for fast lookup
            var attendanceDict = records
                .GroupBy(a => (a.UserId, a.Date.Date))
                .ToDictionary(g => g.Key, g => g.First());

            // Build full attendance including absent users
            var fullAttendance = new List<AttendanceLog>();

            var start = StartDate ?? DateTime.Today;
            var end = EndDate ?? DateTime.Today;

            for (var date = start.Date; date <= end.Date; date = date.AddDays(1))
            {
                foreach (var user in users)
                {
                    if (attendanceDict.TryGetValue((user.Id, date), out var log))
                        fullAttendance.Add(log);
                    else
                        fullAttendance.Add(new AttendanceLog
                        {
                            User = user,
                            UserId = user.Id,
                            Date = date,
                            TimeIn = null,
                            TimeOut = null
                        });
                }
            }

            AttendanceLogs = fullAttendance.Select(a => MapToView(a)).ToList();

            if (!string.IsNullOrEmpty(StatusFilter))
                AttendanceLogs = AttendanceLogs.Where(a => a.Status == StatusFilter).ToList();
        }

        public AttendanceLogView MapToView(AttendanceLog record)
        {
            int? lateMinutes = null;
            int? otMinutes = null;
            string status = "Present";

            if (record.TimeIn.HasValue)
            {
                if (record.TimeIn.Value > cutoffIn)
                    lateMinutes = (int)(record.TimeIn.Value - cutoffIn).TotalMinutes;
            }
            else
            {
                status = "Absent";
            }

            if (record.TimeOut.HasValue)
            {
                if (record.TimeOut.Value < cutoffOut && status != "Absent")
                    status = "Half Day";
                else if (record.TimeOut.Value > cutoffOut)
                    otMinutes = (int)(record.TimeOut.Value - cutoffOut).TotalMinutes;
            }
            else if (status != "Absent")
            {
                status = "Half Day";
            }

            if (status == "Present" && lateMinutes.HasValue && otMinutes.HasValue)
                status = "Late & OT";
            else if (status == "Present" && lateMinutes.HasValue)
                status = "Late";
            else if (status == "Present" && otMinutes.HasValue)
                status = "OT";

            string remarks = "-";
            if (status == "Absent")
                remarks = "Absent";
            else
            {
                if (lateMinutes.HasValue && otMinutes.HasValue)
                    remarks = $"Late by {lateMinutes} mins, OT {otMinutes} mins";
                else if (lateMinutes.HasValue)
                    remarks = $"Late by {lateMinutes} mins";
                else if (otMinutes.HasValue)
                    remarks = $"OT {otMinutes} mins";
            }

            return new AttendanceLogView
            {
                UserEmail = record.User?.Email,
                Status = status,
                Date = record.Date,
                TimeIn = record.TimeIn,
                TimeOut = record.TimeOut,
                LateMinutes = lateMinutes,
                OTMinutes = otMinutes,
                Remarks = remarks
            };
        }

        public async Task<IActionResult> OnPostExportExcelAsync()
        {
            await OnGetAsync(); // Ensure AttendanceLogs is populated

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Attendance");

            // Header
            worksheet.Cell(1, 1).Value = "Email";
            worksheet.Cell(1, 2).Value = "Status";
            worksheet.Cell(1, 3).Value = "Date";
            worksheet.Cell(1, 4).Value = "Time In";
            worksheet.Cell(1, 5).Value = "Time Out";
            worksheet.Cell(1, 6).Value = "Late Minutes";
            worksheet.Cell(1, 7).Value = "OT Minutes";
            worksheet.Cell(1, 8).Value = "Remarks";

            int row = 2;
            foreach (var log in AttendanceLogs)
            {
                worksheet.Cell(row, 1).Value = log.UserEmail;
                worksheet.Cell(row, 2).Value = log.Status;
                worksheet.Cell(row, 3).Value = log.Date.ToShortDateString();
                worksheet.Cell(row, 4).Value = log.TimeIn?.ToString(@"hh\:mm") ?? "-";
                worksheet.Cell(row, 5).Value = log.TimeOut?.ToString(@"hh\:mm") ?? "-";
                worksheet.Cell(row, 6).Value = log.LateMinutes?.ToString() ?? "-";
                worksheet.Cell(row, 7).Value = log.OTMinutes?.ToString() ?? "-";
                worksheet.Cell(row, 8).Value = log.Remarks;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Attendance.xlsx");
        }

        // ViewModel
        public class AttendanceLogView
        {
            public string? UserEmail { get; set; }
            public string Status { get; set; } = "Present";
            public DateTime Date { get; set; }
            public TimeSpan? TimeIn { get; set; }
            public TimeSpan? TimeOut { get; set; }
            public int? LateMinutes { get; set; }
            public int? OTMinutes { get; set; }
            public string Remarks { get; set; } = "-";
        }
    }
}