using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;

namespace ChambaBowls.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class SettingsModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<UserAccount> _passwordHasher;

        public SettingsModel(
            ChambaBowlsContext context,
            IConfiguration config)
        {
            _context = context;
            _config = config;
            _passwordHasher = new PasswordHasher<UserAccount>();
        }

        public List<UserAccount> Users { get; set; } = new();
        public List<string> BackupFiles { get; set; } = new();

        // =========================
        // LOAD PAGE
        // =========================
        public void OnGet()
        {
            Users = _context.Users.ToList();

            string backupDir = Path.Combine(Directory.GetCurrentDirectory(), "Backups");
            if (!Directory.Exists(backupDir))
                Directory.CreateDirectory(backupDir);

            BackupFiles = Directory.GetFiles(backupDir, "*.bak")
                                   .Select(f => Path.GetFileName(f))
                                   .OrderByDescending(f => f)
                                   .ToList();
        }

        // =========================
        // CHANGE PASSWORD 
        // =========================
        public async Task<IActionResult> OnPostChangePasswordAsync(int userId, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                TempData["ErrorMessage"] = "Password cannot be empty.";
                return RedirectToPage();
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToPage();
            }

            
            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Password updated successfully.";
            return RedirectToPage();
        }

        // =========================
        // UPDATE USER ROLE
        // =========================
        public async Task<IActionResult> OnPostUpdateUserAsync(int userId, string systemRole)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToPage();
            }

            var oldRole = user.SystemRole;
            user.SystemRole = systemRole;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"User role updated from {oldRole} to {systemRole} successfully.";

            var currentUserEmail = User.Identity?.Name;
            if (user.Email == currentUserEmail)
            {
                TempData["WarningMessage"] =
                    "Your role has been updated. Please log out and log back in.";
            }

            return RedirectToPage();
        }

        // =========================
        // DELETE USER
        // =========================
        public async Task<IActionResult> OnPostDeleteUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToPage();
            }

            if (user.Email == User.Identity?.Name)
            {
                TempData["ErrorMessage"] = "You cannot delete your own account.";
                return RedirectToPage();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "User deleted successfully.";
            return RedirectToPage();
        }

        // =========================
        // BACKUP DATABASE
        // =========================
        public IActionResult OnPostBackup()
        {
            try
            {
                string backupDir = Path.Combine(
                    Directory.GetCurrentDirectory(), "Backups");

                Directory.CreateDirectory(backupDir);

                string backupFileName =
                    $"ChambaBowlsBackup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";

                string backupPath =
                    Path.Combine(backupDir, backupFileName);

                using var connection =
                    new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                connection.Open();

                using var command = new SqlCommand(
                    $@"BACKUP DATABASE [{connection.Database}]
                       TO DISK = '{backupPath}'
                       WITH INIT, FORMAT;",
                    connection);

                command.ExecuteNonQuery();

                TempData["SuccessMessage"] =
                    $"Backup created: {backupFileName}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] =
                    $"Backup failed: {ex.Message}";
            }

            return RedirectToPage();
        }

        // =========================
        // RESTORE DATABASE
        // =========================
        public async Task<IActionResult> OnPostRestoreAsync(IFormFile backupFile)
        {
            if (backupFile == null || backupFile.Length == 0)
            {
                TempData["ErrorMessage"] =
                    "Please upload a backup file (.bak).";
                return RedirectToPage();
            }

            try
            {
                string restoreDir =
                    Path.Combine(Directory.GetCurrentDirectory(), "RestoreTemp");

                Directory.CreateDirectory(restoreDir);

                string restorePath =
                    Path.Combine(restoreDir, backupFile.FileName);

                using (var stream =
                    new FileStream(restorePath, FileMode.Create))
                {
                    await backupFile.CopyToAsync(stream);
                }

                var builder =
                    new SqlConnectionStringBuilder(
                        _config.GetConnectionString("DefaultConnection"))
                    {
                        InitialCatalog = "master"
                    };

                using var connection =
                    new SqlConnection(builder.ConnectionString);

                connection.Open();

                string dbName =
                    new SqlConnectionStringBuilder(
                        _config.GetConnectionString("DefaultConnection"))
                        .InitialCatalog;

                new SqlCommand(
                    $"ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;",
                    connection).ExecuteNonQuery();

                var restoreCmd = new SqlCommand(
                    $@"RESTORE DATABASE [{dbName}]
                       FROM DISK='{restorePath}'
                       WITH REPLACE;",
                    connection);

                restoreCmd.CommandTimeout = 600;
                restoreCmd.ExecuteNonQuery();

                new SqlCommand(
                    $"ALTER DATABASE [{dbName}] SET MULTI_USER;",
                    connection).ExecuteNonQuery();

                TempData["SuccessMessage"] =
                    "Database restored. Please restart the application.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] =
                    $"Restore failed: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
}
