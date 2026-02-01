using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ChambaBowls.Pages.manager
{
    public class user_attendanceModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public user_attendanceModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public AttendanceLog? LatestLog { get; set; }
        public List<AttendanceLog> RecentLogs { get; set; } = new();

        public async Task OnGetAsync()
        {
            // Get logged-in user's email from claims
            var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(userEmail))
            {
                // No email claim found
                return;
            }

            // Find the user in your Users table
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
            {
                return;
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
        }

        public async Task<IActionResult> OnPostAsync(string action)
        {
            var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(userEmail))
            {
                return Unauthorized();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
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