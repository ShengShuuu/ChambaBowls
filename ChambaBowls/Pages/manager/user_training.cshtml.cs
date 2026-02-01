using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Pages.manager
{
    public class user_trainingModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public user_trainingModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public List<TrainingRecord> AssignedTrainings { get; set; } = new();

        public int TotalCount { get; set; }
        public int CompletedCount { get; set; }
        public double ProgressPercentage { get; set; }

        // Simulated user ID (replace with actual auth logic)
        public int CurrentUserId => 4; // employee@chamba.com

        public async Task OnGetAsync()
        {
            AssignedTrainings = await _context.TrainingRecords
                .Include(r => r.Training)
                .Where(r => r.UserId == CurrentUserId)
                .ToListAsync();

            TotalCount = AssignedTrainings.Count;
            CompletedCount = AssignedTrainings.Count(r => r.Status == "Completed");
            ProgressPercentage = TotalCount > 0 ? (double)CompletedCount / TotalCount * 100 : 0;
        }

        public async Task<IActionResult> OnPostMarkCompletedAsync(int recordId)
        {
            var record = await _context.TrainingRecords.FindAsync(recordId);
            if (record != null && record.UserId == CurrentUserId)
            {
                record.Status = "Completed";
                record.CompletionDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("user_training");
        }
    }
}