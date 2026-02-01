using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;


namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class trainingModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public trainingModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        public List<Training> Trainings { get; set; } = new();
        public List<UserAccount> Users { get; set; } = new();
        public List<TrainingRecord> TrainingRecords { get; set; } = new();

        public async Task OnGetAsync()
        {
            Trainings = await _context.Trainings.ToListAsync();
            Users = await _context.Users.ToListAsync();
            TrainingRecords = await _context.TrainingRecords
                .Include(r => r.User)
                .Include(r => r.Training)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostCreateTrainingAsync(string Title, string Description, DateTime StartDate, DateTime EndDate)
        {
            var training = new Training
            {
                Title = Title,
                Description = Description,
                StartDate = StartDate,
                EndDate = EndDate
            };

            _context.Trainings.Add(training);
            await _context.SaveChangesAsync();
            return RedirectToPage("training");
        }

        public async Task<IActionResult> OnPostMarkCompletedAsync(int recordId)
        {
            var record = await _context.TrainingRecords.FindAsync(recordId);
            if (record != null)
            {
                record.Status = "Completed";
                record.CompletionDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("training");
        }
    }
}