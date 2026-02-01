using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Pages.manager
{
    public class user_leaveModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public user_leaveModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public List<LeaveRequest> ApprovedLeaves { get; set; } = new();

        // Simulated user ID (replace with actual auth logic)
        public int CurrentUserId => 4; // e.g., employee@chamba.com

        public async Task OnGetAsync()
        {
            ApprovedLeaves = await _context.LeaveRequests
                .Where(l => l.UserId == CurrentUserId && l.Status == "Approved")
                .OrderByDescending(l => l.StartDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync(string LeaveType, DateTime StartDate, DateTime EndDate)
        {
            var leave = new LeaveRequest
            {
                UserId = CurrentUserId,
                LeaveType = LeaveType,
                StartDate = StartDate,
                EndDate = EndDate,
                Status = "Pending"
            };

            _context.LeaveRequests.Add(leave);
            await _context.SaveChangesAsync();

            return RedirectToPage("user_leave");
        }
    }
}