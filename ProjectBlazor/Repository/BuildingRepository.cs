



using Microsoft.AspNetCore.Components.Forms;
using System.Linq;

namespace ProjectBlazor.Repository
{
    public class BuildingRepository:IBuildingRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public BuildingRepository(ApplicationDbContext db, IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;
        }


        public async Task<Building> CreateAsync(Building obj)
        {
            await _db.Buildings.AddAsync(obj);
            await _db.SaveChangesAsync();
            return obj;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            // ตรวจสอบว่ามีชั้นหรือไม่
            var hasFloors = await _db.Floors.AnyAsync(f => f.BuildingId == id);

            if (hasFloors)
            {
                Console.WriteLine("ไม่สามารถลบอาคารได้เพราะยังมีชั้นอยู่");
                return false; // หรือโยน exception
            }

            var building = await _db.Buildings.FirstOrDefaultAsync(b => b.Id == id);

            if (building != null)
            {
                // ลบภาพ
                if (!string.IsNullOrWhiteSpace(building.ImageUrls))
                {
                    var imagePaths = building.ImageUrls.Split(';', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var path in imagePaths)
                    {
                        DeleteFileFromWwwroot(path);
                    }
                }

                _db.Buildings.Remove(building);
                return (await _db.SaveChangesAsync()) > 0;
            }

            return false;
        }



        // 🔧 ฟังก์ชันช่วยลบไฟล์ใน wwwroot
        private void DeleteFileFromWwwroot(string relativePath)
        {
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath.TrimStart('/'));
            if (File.Exists(filePath))
            {
                try
                {
                    File.Delete(filePath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ไม่สามารถลบไฟล์: {filePath} - {ex.Message}");
                }
            }
        }



        public async Task<IEnumerable<Building>> GetAllAsync()
        {
            return await _db.Buildings.ToListAsync();
        }

        public async Task<Building> GetAsync(int id)
        {
            var obj = await _db.Buildings.FirstOrDefaultAsync(u => u.Id == id);
            if (obj == null)
            {
                return new Building();
            }
            return obj;
        }

        public async Task<Building> UpdateAsync(Building obj)
        {
            var objFromDb = await _db.Buildings.FirstOrDefaultAsync(u => u.Id == obj.Id);
            if (objFromDb is not null)
            {
                objFromDb.BuildingName = obj.BuildingName;
                objFromDb.Description = obj.Description;
                objFromDb.NumberOfFloor = obj.NumberOfFloor;
                objFromDb.UpdatedAt = DateTime.UtcNow;

                _db.Buildings.Update(objFromDb);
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

            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "Buildings");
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
                    savedPaths.Add($"images/Buildings/{fileName}"); // ❌ ไม่มี `/` นำหน้า

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"บันทึกไฟล์ {file.Name} ล้มเหลว: {ex.Message}");
                }
            }

            return savedPaths;
        }


        public async Task<bool> IsNameDuplicateAsync(string buildingName, int? id = null)
        {
            return await _db.Buildings
                .AnyAsync(b => b.BuildingName == buildingName && (id == null || b.Id != id));
        }





    }
}
