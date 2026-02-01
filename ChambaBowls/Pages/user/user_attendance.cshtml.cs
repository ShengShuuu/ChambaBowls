using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChambaBowls.Pages.user
{
    [Authorize(Roles = "Employee")] // ? Only Employees can access
    public class user_attendanceModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public user_attendanceModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public AttendanceLog? LatestLog { get; set; }
        public List<AttendanceLog> RecentLogs { get; set; } = new();

        // ===============================
        // GET CURRENT USER ID FROM CLAIMS
        // ===============================
        private int CurrentUserId
        {
            get
            {
                var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                return int.TryParse(claim, out int id) ? id : 0;
            }
        }

        // ===============================
        // ON GET
        // ===============================
        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _context.Users.FindAsync(CurrentUserId);
            if (user == null)
            {
                return Unauthorized();
            }

            var userId = user.Id;

            LatestLog = await _context.AttendanceLogs
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.Date)
                .FirstOrDefaultAsync();

            var sevenDaysAgo = DateTime.Today.AddDays(-7);
            RecentLogs = await _context.AttendanceLogs
                .Where(a => a.UserId == userId && a.Date >= sevenDaysAgo)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            return Page();
        }

        // ===============================
        // POST ACTION (TimeIn / TimeOut)
        // ===============================
        public async Task<IActionResult> OnPostAsync(string action)
        {
            var user = await _context.Users.FindAsync(CurrentUserId);
            if (user == null)
            {
                return Unauthorized();
            }

            var userId = user.Id;
            var today = DateTime.Today;

            var log = await _context.AttendanceLogs
                .FirstOrDefaultAsync(a => a.UserId == userId && a.Date == today);

            if (log == null)
            {
                log = new AttendanceLog
                {
                    UserId = userId,
                    Date = today,
                    Status = "Present"
                };
                _context.AttendanceLogs.Add(log);
            }

            if (action == "timein")
            {
                log.TimeIn = DateTime.Now.TimeOfDay;

                var cutoffIn = new TimeSpan(10, 0, 0); // 10:00 AM
                log.Status = log.TimeIn > cutoffIn ? "Late" : "Present";
            }
            else if (action == "timeout")
            {
                log.TimeOut = DateTime.Now.TimeOfDay;

                var cutoffOut = new TimeSpan(20, 0, 0); // 8:00 PM
                if (log.TimeOut > cutoffOut)
                {
                    log.Status = log.Status == "Late" ? "Late & OT" : "OT";
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }
    }
}