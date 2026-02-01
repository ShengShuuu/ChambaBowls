using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace ChambaBowls.Pages.Admin
{
    [Authorize(Roles = "Admin")] // ✅ Only Admins can access
    public class AnnouncementModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public AnnouncementModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Announcement Announcement { get; set; } = new Announcement
        {
            StartDate = DateTime.Now // default today
        };

        public IList<Announcement> Announcements { get; set; } = new List<Announcement>();

        public async Task OnGetAsync()
        {
            await LoadAnnouncementsAsync();

            // Ensure StartDate is set
            if (Announcement.StartDate == default)
                Announcement.StartDate = DateTime.Now;
        }

        public async Task<IActionResult> OnGetEditAsync(int id)
        {
            var item = await _context.Announcements.FindAsync(id);
            if (item == null)
                return NotFound();

            Announcement = item;
            await LoadAnnouncementsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validation: StartDate < EndDate
            if (Announcement.EndDate.HasValue && Announcement.EndDate.Value < Announcement.StartDate)
            {
                ModelState.AddModelError("Announcement.EndDate", "End Date cannot be before Start Date.");
            }

            if (!ModelState.IsValid)
            {
                await LoadAnnouncementsAsync();
                return Page();
            }

            if (Announcement.Id == 0)
            {
                // New Announcement
                _context.Announcements.Add(Announcement);
            }
            else
            {
                // Update existing
                _context.Attach(Announcement).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var item = await _context.Announcements.FindAsync(id);
            if (item != null)
            {
                _context.Announcements.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        private async Task LoadAnnouncementsAsync()
        {
            Announcements = await _context.Announcements
                .OrderByDescending(a => a.StartDate)
                .ToListAsync();
        }
    }
}