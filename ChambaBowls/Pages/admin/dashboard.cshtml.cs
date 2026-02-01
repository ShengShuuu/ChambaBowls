using ChambaBowls.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")] // ✅ Only Admins can access the dashboard
    public class dashboardModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public dashboardModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public int TotalEmployees { get; set; }
        public int OpenJobPosts { get; set; }
        public int PendingLeaveRequests { get; set; }
        public int TotalApplications { get; set; }
        public int PresentToday { get; set; }
        public int AbsentToday { get; set; }

        public async Task OnGetAsync()
        {
            var today = DateTime.Today;

            TotalEmployees = await _context.Users
                .CountAsync(u => u.SystemRole == "Employee");

            OpenJobPosts = await _context.RecruitmentPosts
                .CountAsync(r => r.Status == "Open");

            PendingLeaveRequests = await _context.LeaveRequests
                .CountAsync(l => l.Status == "Pending");

            TotalApplications = await _context.JobApplications
                .CountAsync();

            PresentToday = await _context.AttendanceLogs
                .CountAsync(a => a.Date.Date == today && a.Status == "Present");

            AbsentToday = await _context.AttendanceLogs
                .CountAsync(a => a.Date.Date == today && a.Status == "Absent");
        }
    }
}