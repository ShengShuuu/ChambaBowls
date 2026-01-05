using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ChambaBowls.Pages.admin
{
    public class employee_relationsModel : PageModel
    {
        private readonly ChambaBowlsContext _context;

        public employee_relationsModel(ChambaBowlsContext context)
        {
            _context = context;
        }

        // 🔹 Attendance summary records
        public List<EmployeeRelationRecord> RelationRecords { get; set; } = new();

        // 🔹 Incident Reports
        public List<IncidentReport> DisciplinaryRecords { get; set; } = new();

        // 🔹 Employee Notes
        public List<EmployeeNote> EmployeeNotes { get; set; } = new();

        // 🔹 Filters
        public string? SearchTerm { get; set; }
        public DateTime? SelectedMonth { get; set; }

        public async Task OnGetAsync(string? search, DateTime? month)
        {
            SearchTerm = search;
            SelectedMonth = month ?? DateTime.Today;

            var start = new DateTime(SelectedMonth.Value.Year, SelectedMonth.Value.Month, 1);
            var end = start.AddMonths(1);

            // Attendance summary
            var query = _context.AttendanceLogs
                .Include(a => a.User)
                .Where(a => a.Date >= start && a.Date < end);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(a => a.User.Email.Contains(search));
            }

            RelationRecords = await query
                 .GroupBy(a => new { a.User.Id, a.User.Email, a.User.JobTitle })
                .Select(g => new EmployeeRelationRecord
                {
                    Email = g.Key.Email,
                    JobTitle = g.Key.JobTitle,
                    PresentCount = g.Count(x => x.Status == "Present"),
                    AbsentCount = g.Count(x => x.Status == "Absent"),
                    LateCount = g.Count(x => x.Status == "Late")
                })
                .ToListAsync();

            // Incident Reports
            DisciplinaryRecords = await _context.IncidentReports
                .Where(ir => string.IsNullOrEmpty(search) || ir.Email.Contains(search))
                .OrderByDescending(ir => ir.DateFiled)
                .ToListAsync();

            // Employee Notes
            EmployeeNotes = await _context.EmployeeNotes
                .Where(n => string.IsNullOrEmpty(search) || n.Email.Contains(search))
                .OrderByDescending(n => n.DateFiled)
                .ToListAsync();
        }
    }

    // Attendance summary record
    public class EmployeeRelationRecord
    {
        public int UserId { get; set; }   
        public string Email { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int LateCount { get; set; }
    }
}