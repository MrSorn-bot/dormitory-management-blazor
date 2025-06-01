using Microsoft.EntityFrameworkCore;
using ProjectBlazor.Data;
using ProjectBlazor.Migrations;
using ProjectBlazor.Repository.IRepository;

namespace ProjectBlazor.Repository
{
    public class RoomRentalRepository : IRoomRentalRepository
    {
        private readonly ApplicationDbContext _db;

        public RoomRentalRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        // Create new room rental
        public async Task<RoomRental> Create(RoomRental roomRental)
        {
            if (roomRental == null) throw new ArgumentNullException(nameof(roomRental));

            await _db.RoomRentals.AddAsync(roomRental);
            await _db.SaveChangesAsync();
            return roomRental;
        }
      

        // Delete a room rental by ID
        public async Task<bool> Delete(int id)
        {
            var obj = await _db.RoomRentals.FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                _db.RoomRentals.Remove(obj);
                return (await _db.SaveChangesAsync()) > 0;
            }
            return false;
        }

        // Get a specific room rental with related Room and User
        public async Task<RoomRental> Get(int id)
        {
            return await _db.RoomRentals
                .Include(r => r.User)
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.RoomType)
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.Floor)
                        .ThenInclude(f => f.Building)
                .Include(r => r.MonthlyBills)
                .FirstOrDefaultAsync(x => x.Id == id);
        }


        // Get all room rentals with related Room and User
        public async Task<List<RoomRental>> GetAll()
        {
            return await _db.RoomRentals
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.RoomType)
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.Floor)
                        .ThenInclude(f => f.Building)
                .Include(r => r.User)
                .Include(r => r.MonthlyBills)
                .ToListAsync();
        }
        public async Task<List<RoomRental>> GetRentalsWithoutBillThisMonthAsync()
        {
            var now = DateTime.Now;

            return await _db.RoomRentals
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.RoomType)
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.Floor)
                        .ThenInclude(f => f.Building)
                .Include(r => r.User)
                .Include(r => r.MonthlyBills)
                .Where(r => r.IsActive &&
                            (r.MonthlyBills == null ||
                             !r.MonthlyBills.Any(b => b.BillDate.Month == now.Month && b.BillDate.Year == now.Year)))
                .ToListAsync();
        }
        public async Task<int> CountPaidBillsAsync(int rentalId)
        {
            return await _db.MonthlyBills
                .Where(b => b.RoomRentalId == rentalId && b.IsPaid)
                .CountAsync();
        }
        public async Task<List<MonthlyBill>> GetPaidBillsByRentalIdAsync(int rentalId)
        {
            return await _db.MonthlyBills
                .Include(b => b.RoomRental) // ถ้าต้องการข้อมูลเชื่อมต่อกับ RoomRental
                    .ThenInclude(r => r.Room)
                        .ThenInclude(rt => rt.RoomType)
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(rm => rm.Floor)
                            .ThenInclude(f => f.Building)
                .Where(b => b.RoomRentalId == rentalId && b.IsPaid)
                .ToListAsync();
        }
        // Update an existing room rental
        public async Task<RoomRental> Update(RoomRental roomRental)
        {
            var objFromDb = await _db.RoomRentals.FirstOrDefaultAsync(u => u.Id == roomRental.Id);
            if (objFromDb != null)
            {
                // Update only valid fields
                objFromDb.RoomId = roomRental.RoomId;
                objFromDb.UserId = roomRental.UserId;
                objFromDb.StartDate = roomRental.StartDate;
                objFromDb.EndDate = roomRental.EndDate;
                objFromDb.IsActive = roomRental.IsActive;

                _db.RoomRentals.Update(objFromDb);
                await _db.SaveChangesAsync();
                return objFromDb;
            }
            return roomRental;
        }
        public async Task<List<MonthlyBill>> GetUnpaidBillsByRentalIdAsync(int rentalId)
        {
            return await _db.MonthlyBills
                .Where(b => b.RoomRentalId == rentalId && !b.IsPaid)
                .OrderBy(b => b.BillDate)
                .ToListAsync();
        }

        // ดึงรายการทั้งหมดของผู้ใช้คนนั้น
        public async Task<List<RoomRental>> GetAllByUserAsync(string userId)
        {
            return await _db.RoomRentals
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.RoomType)
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.Floor)
                        .ThenInclude(f => f.Building)
                .Include(r => r.User)
                .Include(r => r.MonthlyBills)
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task<RoomRental?> GetByIdWithDetailsAsync(int id)
        {
            return await _db.RoomRentals
                .Include(r => r.User)
                .Include(r => r.Room)
                    .ThenInclude(rt => rt.RoomType)
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.Floor)
                        .ThenInclude(f => f.Building)
                .Include(r => r.MonthlyBills)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
        public async Task<MonthlyBill?> GetLatestMonthlyBillByRentalIdAsync(int rentalId)
        {
            return await _db.MonthlyBills
                .Where(b => b.RoomRentalId == rentalId)
                .OrderByDescending(b => b.BillDate)
                .FirstOrDefaultAsync();
        }

        public async Task<RentalRequest> GetByIdWithRoomAndUserAsync(int id)
        {
            return await _db.RentalRequests
                .Include(r => r.Room)
                    .ThenInclude(rt => rt.RoomType)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
        public async Task<RoomRental?> GetByUserIdAsync(string userId)
        {
            return await _db.RoomRentals
                .Include(r => r.Room)
                    .ThenInclude(rt => rt.RoomType)
                .Include(r => r.Room)
                    .ThenInclude(rm => rm.Floor)
                        .ThenInclude(f => f.Building)
                .Include(r => r.User)
                .Include(r => r.MonthlyBills)
                .FirstOrDefaultAsync(r => r.UserId == userId && r.IsActive);
        }

        public async Task CreateAsync(RoomRental rental)
        {
            _db.RoomRentals.Add(rental);
            await _db.SaveChangesAsync();
        }
        public async Task<int> GetMonthsOverdue(int rentalId, DateTime startDate)
        {
            var today = DateTime.Today;
            int months = (today.Year - startDate.Year) * 12 + today.Month - startDate.Month;

            var paid = await _db.MonthlyBills
                .CountAsync(b => b.RoomRentalId == rentalId && b.IsPaid);

            return Math.Max(0, months - paid);
        }

        public async Task CreateMonthlyBillAsync(int rentalId)
        {
            var rental = await _db.RoomRentals
                .Include(r => r.Room)
                    .ThenInclude(r => r.RoomType)
                .Include(r => r.Room)
                    .ThenInclude(r => r.Floor)
                        .ThenInclude(f => f.Building)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == rentalId);

            if (rental != null)
            {
                var newBill = new MonthlyBill
                {
                    RoomRentalId = rentalId,
                    BillDate = DateTime.Today,
                    RoomRent = rental.Room.RoomType.PricePerMonth ?? 0,
                    WaterBill = 0,
                    ElectricityBill = 0,
                    IsPaid = false,  // ตั้งเป็น false เพราะบิลใหม่มักยังไม่จ่าย
                    CreatedAt = DateTime.Now // สมมติมีฟิลด์ CreatedAt จะดีมาก
                };

                _db.MonthlyBills.Add(newBill);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<RoomRental?> GetActiveRentalByUserIdAsync(string userId)
        {
            return await _db.RoomRentals
                .Include(r => r.User)
                .Include(r => r.MonthlyBills)
                .Include(r => r.Room)
                    .ThenInclude(room => room.RoomType)
                .Include(r => r.Room)
                    .ThenInclude(room => room.Floor)
                        .ThenInclude(floor => floor.Building)
                .FirstOrDefaultAsync(r => r.UserId == userId && r.IsActive);
        }


        public async Task<List<MonthlyBill>> GetAllBillsByRentalIdAsync(int rentalId)
        {
            return await _db.MonthlyBills
                .Where(b => b.RoomRentalId == rentalId)
                .OrderByDescending(b => b.BillDate)
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(RoomRental rental)
        {
            try
            {
                _db.RoomRentals.Update(rental);
                await _db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<List<MonthlyBill>> GetUnpaidBillsWithMonthAsync(int rentalId)
        {
            return await _db.MonthlyBills
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(rt => rt.RoomType)
                .Include(b => b.RoomRental)
                    .ThenInclude(r => r.Room)
                        .ThenInclude(rm => rm.Floor)
                            .ThenInclude(f => f.Building)
                .Where(b => b.RoomRentalId == rentalId && !b.IsPaid)
                .OrderBy(b => b.BillDate)
                .ToListAsync();
        }


    }
}
