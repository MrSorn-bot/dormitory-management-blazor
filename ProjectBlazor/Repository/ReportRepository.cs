using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using ProjectBlazor.Data;
using ProjectBlazor.Repository.IRepository;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectBlazor.Repository
{
    public class ReportRepository : IReportRepository
    {
        private readonly ApplicationDbContext _db;

        public ReportRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IssueReport> CreateAsync(IssueReport issueReport)
        {
            issueReport.CreatedAt = DateTime.Now;
            issueReport.UpdatedAt = DateTime.Now;
            await _db.IssueReports.AddAsync(issueReport);
            await _db.SaveChangesAsync();
            return issueReport;
        }

        public async Task<IssueReport> UpdateAsync(IssueReport updatedReport)
        {
            var existingReport = await _db.IssueReports.FirstOrDefaultAsync(r => r.Id == updatedReport.Id);
            if (existingReport != null)
            {
                existingReport.Title = updatedReport.Title;
                existingReport.Description = updatedReport.Description;
                existingReport.ImageUrls = updatedReport.ImageUrls;
                existingReport.Status = updatedReport.Status;
                existingReport.UpdatedAt = DateTime.Now;

                await _db.SaveChangesAsync();
                return existingReport;
            }
            return updatedReport;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var report = await _db.IssueReports.FirstOrDefaultAsync(r => r.Id == id);

            if (report == null)
                return false;

            _db.IssueReports.Remove(report);
            return (await _db.SaveChangesAsync()) > 0;
        }

        public async Task<IEnumerable<IssueReport>> GetAllAsync()
        {
            return await _db.IssueReports
                .Include(r => r.RoomRental)
                .ToListAsync();
        }
        public async Task<List<IssueReport>> GetAllWithRentalAsync()
        {
            return await _db.IssueReports
                .Include(r => r.RoomRental)
                    .ThenInclude(rr => rr.User)
                .Include(r => r.RoomRental.Room)
                .ToListAsync();
        }

        public async Task<IssueReport?> GetAsync(int id)
        {
            return await _db.IssueReports
                .Include(r => r.RoomRental)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
        public async Task<List<string>> SaveImagesAsync(List<(IBrowserFile file, byte[] content)> files)
        {
            var savedPaths = new List<string>();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            const long maxFileSize = 50 * 1024 * 1024;

            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "Report");
            Directory.CreateDirectory(uploadFolder);

            foreach (var (file, content) in files ?? new())
            {
                var ext = Path.GetExtension(file.Name).ToLowerInvariant();
                if (!allowedExtensions.Contains(ext)) continue;

                try
                {
                    var fileName = $"{Guid.NewGuid()}{ext}";
                    var fullPath = Path.Combine(uploadFolder, fileName);

                    await File.WriteAllBytesAsync(fullPath, content);
                    savedPaths.Add($"images/Report/{fileName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"บันทึกไฟล์ {file.Name} ล้มเหลว: {ex.Message}");
                }
            }

            return savedPaths;
        }
    }
}
