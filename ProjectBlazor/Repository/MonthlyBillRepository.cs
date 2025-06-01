using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using ProjectBlazor.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace ProjectBlazor.Repository
{
    public class MonthlyBillRepository : IMonthlyBillRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public MonthlyBillRepository(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ✅ สร้างบิลใหม่
        public async Task<MonthlyBill> Create(MonthlyBill bill)
        {
            if (bill == null) throw new ArgumentNullException(nameof(bill));

            bill.BillNumber = await GenerateBillNumberAsync();
            await _db.MonthlyBills.AddAsync(bill);
            await _db.SaveChangesAsync();
            return bill;
        }

        // ✅ อัปเดตบิล
        public async Task<MonthlyBill> Update(MonthlyBill bill)
        {
            var billFromDb = await _db.MonthlyBills.FirstOrDefaultAsync(b => b.Id == bill.Id);
            if (billFromDb != null)
            {
                billFromDb.WaterBill = bill.WaterBill;
                billFromDb.ElectricityBill = bill.ElectricityBill;
                billFromDb.RoomRent = bill.RoomRent;
                billFromDb.BillDate = bill.BillDate;
                billFromDb.IsPaid = bill.IsPaid;
                billFromDb.RoomRentalId = bill.RoomRentalId;
                billFromDb.Amount = bill.WaterBill + bill.ElectricityBill + bill.RoomRent;

                _db.MonthlyBills.Update(billFromDb);
                await _db.SaveChangesAsync();
                return billFromDb;
            }
            return bill;
        }

        // ✅ ลบบิล
        public async Task<bool> Delete(int id)
        {
            var bill = await _db.MonthlyBills.FirstOrDefaultAsync(b => b.Id == id);
            if (bill != null)
            {
                _db.MonthlyBills.Remove(bill);
                return (await _db.SaveChangesAsync()) > 0;
            }
            return false;
        }

        // ✅ ดึงบิลทั้งหมด
        public async Task<List<MonthlyBill>> GetAll()
        {
            return await _db.MonthlyBills
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.User)
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(room => room.RoomType)
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(room => room.Floor)
                            .ThenInclude(floor => floor.Building)
                .ToListAsync();
        }

        // ✅ ดึงบิลตาม ID
        public async Task<MonthlyBill?> Get(int id)
        {
            return await _db.MonthlyBills
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.User)
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(room => room.RoomType)
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(room => room.Floor)
                            .ThenInclude(floor => floor.Building)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        // ✅ สร้างบิลใหม่จากการเช่า
        public async Task<MonthlyBill?> GenerateMonthlyBillAsync(int roomRentalId, decimal water, decimal electricity, DateTime billDate, string signatureUrl)
        {
            var rental = await _db.RoomRentals
                .Include(r => r.Room)
                    .ThenInclude(room => room.RoomType)
                .Include(r => r.MonthlyBills)
                .FirstOrDefaultAsync(r => r.Id == roomRentalId && r.IsActive);

            if (rental == null || rental.Room?.RoomType == null)
                return null;

            bool alreadyExists = rental.MonthlyBills
                .Any(b => b.BillDate.Year == billDate.Year && b.BillDate.Month == billDate.Month);

            if (alreadyExists)
                return null;

            decimal roomRent = rental.Room.RoomType.PricePerMonth ?? 0;
            decimal total = roomRent + water + electricity;

            var newBill = new MonthlyBill
            {
                RoomRentalId = rental.Id,
                BillDate = billDate,
                RoomRent = roomRent,
                WaterBill = water,
                ElectricityBill = electricity,
                Amount = total,
                IsPaid = false,
                BillNumber = await GenerateBillNumberAsync(),
                SignatureUrl = signatureUrl
            };

            await _db.MonthlyBills.AddAsync(newBill);
            await _db.SaveChangesAsync();

            return newBill;
        }

        // ✅ เพิ่มลายเซ็นหลังชำระเงิน
      


        // ✅ อัปโหลดรูปภาพลายเซ็น
        public async Task<List<string>> SaveImagesAsync(List<(IBrowserFile file, byte[] content)> files)
        {
            var savedPaths = new List<string>();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            const long maxFileSize = 50 * 1024 * 1024;

            var uploadFolder = Path.Combine(_env.WebRootPath, "images", "MonthlyBill");
            Directory.CreateDirectory(uploadFolder);

            foreach (var (file, content) in files ?? new())
            {
                var ext = Path.GetExtension(file.Name).ToLowerInvariant();
                if (!allowedExtensions.Contains(ext)) continue;
                if (file.Size > maxFileSize || content.Length > maxFileSize) continue;

                try
                {
                    var fileName = $"{Guid.NewGuid()}{ext}";
                    var fullPath = Path.Combine(uploadFolder, fileName);
                    await File.WriteAllBytesAsync(fullPath, content);

                    savedPaths.Add($"images/MonthlyBill/{fileName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"บันทึกไฟล์ {file.Name} ล้มเหลว: {ex.Message}");
                }
            }

            return savedPaths;
        }

        // ✅ ดึงบิลจาก Stripe Session
        public async Task<MonthlyBill?> GetByStripeSessionIdAsync(string sessionId)
        {
            return await _db.MonthlyBills
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.User)
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(room => room.RoomType)
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(room => room.Floor)
                            .ThenInclude(floor => floor.Building)
                .FirstOrDefaultAsync(b => b.StripeSessionId == sessionId);
        }

        // ✅ อัปเดตสถานะการจ่ายเงิน
        public async Task UpdatePaymentStatusAsync(int billId, string paymentIntentId)
        {
            var bill = await _db.MonthlyBills.FindAsync(billId);
            if (bill != null)
            {
                bill.IsPaid = true;
                bill.StripePaymentIntentId = paymentIntentId;
                await _db.SaveChangesAsync();
            }
        }

        // ✅ สร้างเลขบิลอัตโนมัติ
        private async Task<string> GenerateBillNumberAsync()
        {
            var lastBill = await _db.MonthlyBills
                .OrderByDescending(b => b.Id)
                .FirstOrDefaultAsync();

            int nextId = (lastBill?.Id ?? 0) + 1;
            string yearMonth = DateTime.Now.ToString("yyyyMM");
            return $"BILL-{yearMonth}-{nextId:D5}";
        }
    }
}
