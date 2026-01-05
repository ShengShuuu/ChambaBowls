using ChambaBowls.Data;
using ChambaBowls.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace ChambaBowls.Pages.admin
{
    public class SettingsModel : PageModel
    {
        private readonly ChambaBowlsContext _context;
        private readonly IConfiguration _config;

        public SettingsModel(ChambaBowlsContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public List<UserAccount> Users { get; set; } = new();
        public List<string> BackupFiles { get; set; } = new();

        public void OnGet()
        {
            // Get all users
            Users = _context.Users.ToList();

            // Get existing backup files
            string backupDir = Path.Combine(Directory.GetCurrentDirectory(), "Backups");
            if (!Directory.Exists(backupDir))
                Directory.CreateDirectory(backupDir);

            BackupFiles = Directory.GetFiles(backupDir, "*.bak")
                                   .Select(f => Path.GetFileName(f))
                                   .OrderByDescending(f => f)
                                   .ToList();
        }

        // Change Admin Password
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

            user.PasswordHash = newPassword; // TODO: hash in production
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Password updated successfully.";
            return RedirectToPage();
        }

        // Backup database to local project folder
        public IActionResult OnPostBackup()
        {
            try
            {
                string projectRoot = Directory.GetCurrentDirectory();
                string backupDir = Path.Combine(projectRoot, "Backups");
                if (!Directory.Exists(backupDir))
                    Directory.CreateDirectory(backupDir);

                string backupFileName = $"ChambaBowlsBackup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                string backupPath = Path.Combine(backupDir, backupFileName);

                string connectionString = _config.GetConnectionString("DefaultConnection");

                using var connection = new SqlConnection(connectionString);
                connection.Open();

                using var command = new SqlCommand(
                    $@"BACKUP DATABASE [{connection.Database}] TO DISK = '{backupPath}' WITH INIT, FORMAT;",
                    connection);

                command.ExecuteNonQuery();

                TempData["SuccessMessage"] = $"Backup created: {backupFileName}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Backup failed: {ex.Message}";
            }

            return RedirectToPage();
        }

        // Restore from uploaded backup
        public async Task<IActionResult> OnPostRestoreAsync(IFormFile backupFile)
        {
            if (backupFile == null || backupFile.Length == 0)
            {
                TempData["ErrorMessage"] = "Please upload a backup file (.bak).";
                return RedirectToPage();
            }

            try
            {
                // Save uploaded backup temporarily
                string projectRoot = Directory.GetCurrentDirectory();
                string restoreDir = Path.Combine(projectRoot, "RestoreTemp");
                if (!Directory.Exists(restoreDir))
                    Directory.CreateDirectory(restoreDir);

                string restorePath = Path.Combine(restoreDir, Path.GetFileName(backupFile.FileName));

                using (var stream = new FileStream(restorePath, FileMode.Create))
                {
                    await backupFile.CopyToAsync(stream);
                }

                // Connect to master database to restore
                var builder = new SqlConnectionStringBuilder(_config.GetConnectionString("DefaultConnection"))
                {
                    InitialCatalog = "master"
                };

                using var connection = new SqlConnection(builder.ConnectionString);
                connection.Open();

                string dbName = new SqlConnectionStringBuilder(_config.GetConnectionString("DefaultConnection")).InitialCatalog;

                // Force single user
                using (var cmd = new SqlCommand(
                    $"ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;", connection))
                {
                    cmd.ExecuteNonQuery();
                }

                // Restore database
                using (var cmd = new SqlCommand(
                    $@"RESTORE DATABASE [{dbName}] FROM DISK='{restorePath}' WITH REPLACE;", connection))
                {
                    cmd.CommandTimeout = 600; // 10 minutes
                    cmd.ExecuteNonQuery();
                }

                // Set back to multi-user
                using (var cmd = new SqlCommand(
                    $"ALTER DATABASE [{dbName}] SET MULTI_USER;", connection))
                {
                    cmd.ExecuteNonQuery();
                }

                TempData["SuccessMessage"] = "Database restored successfully. Please restart the application.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Restore failed: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
}
