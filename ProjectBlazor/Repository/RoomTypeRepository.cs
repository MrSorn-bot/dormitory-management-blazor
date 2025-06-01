using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using ProjectBlazor.Repository.IRepository;
using System.Linq;

namespace ProjectBlazor.Repository
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        private readonly ApplicationDbContext _db;
       

        public RoomTypeRepository(ApplicationDbContext db)
        {
            _db = db;
           
        }

        public async Task<RoomType> CreateAsync(RoomType obj)
        {
            await _db.RoomTypes.AddAsync(obj);
            await _db.SaveChangesAsync();
            return obj;
        }

        public async Task DeleteAsync(int id)
        {
            var roomType = await _db.RoomTypes
                .Include(rt => rt.Rooms) // Include rooms to check if any rooms are associated with the RoomType
                .FirstOrDefaultAsync(rt => rt.Id == id);

            if (roomType != null)
            {
                // Check if the RoomType has any associated Rooms
                if (roomType.Rooms?.Any() == true)
                {
                    throw new InvalidOperationException("Cannot delete RoomType because it has associated rooms.");
                }

                // 🔥 ลบไฟล์รูปภาพจาก wwwroot
                if (!string.IsNullOrWhiteSpace(roomType.ImageUrls))
                {
                    var imagePaths = roomType.ImageUrls.Split(';', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var imagePath in imagePaths)
                    {
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imagePath.TrimStart('/'));
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                    }
                }

                // ลบ RoomType
                _db.RoomTypes.Remove(roomType);
                await _db.SaveChangesAsync();
            }
        }




        public async Task<List<RoomType>> GetAllAsync()
        {
            return await _db.RoomTypes.ToListAsync();
        }

        public async Task<RoomType> GetAsync(int id)
        {
            var obj = await _db.RoomTypes.FirstOrDefaultAsync(u => u.Id == id);
            return obj ?? new RoomType();
        }

        public async Task<RoomType> UpdateAsync(RoomType obj)
        {
            var objFromDb = await _db.RoomTypes.FirstOrDefaultAsync(u => u.Id == obj.Id);
            if (objFromDb != null)
            {
                objFromDb.TypeName = obj.TypeName;
                objFromDb.Description = obj.Description;
                objFromDb.PricePerMonth = obj.PricePerMonth;
           

                _db.RoomTypes.Update(objFromDb);
                await _db.SaveChangesAsync();
                return objFromDb;
            }
            return obj;
        }

        public async Task<List<string>> SaveImagesAsync(List<(IBrowserFile file, byte[] content)> files)
        {
            var savedPaths = new List<string>();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            const long maxFileSize = 50 * 1024 * 1024;

            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "RoomType");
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
                    savedPaths.Add($"images/RoomType/{fileName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"บันทึกไฟล์ {file.Name} ล้มเหลว: {ex.Message}");
                }
            }

            return savedPaths;
        }


        public async Task<bool> IsRoomTypeNameExists(string name, int id)
        {
            return await _db.RoomTypes
                .AnyAsync(rt => rt.TypeName == name && rt.Id != id);
        }

    }
}
