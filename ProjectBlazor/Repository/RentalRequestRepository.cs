using Microsoft.EntityFrameworkCore;
using ProjectBlazor.Data; // ปรับตาม namespace ของ DbContext

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectBlazor.Repository
{
    public class RentalRequestRepository : IRentalRequestRepository
    {
        private readonly ApplicationDbContext _db;

        public RentalRequestRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<RentalRequest> CreateAsync(RentalRequest request)
        {
            _db.RentalRequests.Add(request);
            await _db.SaveChangesAsync();
            return request;
        }

        public async Task<RentalRequest> GetByIdAsync(int id)
        {
            return await _db.RentalRequests
                .Include(r => r.Room)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<RentalRequest>> GetAllAsync()
        {
            return await _db.RentalRequests
                .Include(r => r.Room)
                .Include(r => r.User)
                .ToListAsync();
        }

        public async Task<List<RentalRequest>> GetByUserIdAsync(string userId)
        {
            return await _db.RentalRequests
                .Where(r => r.UserId == userId)
                .Include(r => r.Room)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
        }

        public async Task<bool> ApproveAsync(int requestId)
        {
            var request = await _db.RentalRequests.FindAsync(requestId);
            if (request == null) return false;

            request.Status = "Approved";

            var rental = new RoomRental
            {
                RoomId = request.RoomId,
                UserId = request.UserId,
                StartDate = request.RequestedStartDate,
                IsActive = true
            };

            var room = await _db.Rooms.FindAsync(request.RoomId);
            if (room != null)
            {
                room.IsAvailable = false;
            }

            _db.RoomRentals.Add(rental);
            await _db.SaveChangesAsync();
            return true;
        }




        public async Task<bool> RejectAsync(int requestId, string? adminNote = null)
        {
            var request = await _db.RentalRequests.FindAsync(requestId);
            if (request == null) return false;

            request.Status = "Rejected";
            request.AdminNote = adminNote;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var request = await _db.RentalRequests.FindAsync(id);
            if (request == null) return false;

            _db.RentalRequests.Remove(request);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<RentalRequest>> GetByUserAsync(string userId)
        {
            return await _db.RentalRequests
                .Include(r => r.Room)
                    //.ThenInclude(r => r.Building)
                .Include(r => r.Room)
                    .ThenInclude(r => r.RoomType)
                .Include(r => r.User)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
        }
        public async Task<RentalRequest> GetByIdWithDetailsAsync(int id)
        {
            return await _db.RentalRequests
                .Include(r => r.Room)
                    .ThenInclude(room => room.RoomType)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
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
        public async Task<RentalRequest> UpdateAsync(RentalRequest request)
        {
            _db.RentalRequests.Update(request);
            await _db.SaveChangesAsync();
            return request;
        }

        public async Task<IEnumerable<RentalRequest>> GetAllWithRoomAndUserAsync()
        {
            return await _db.RentalRequests
                .Include(r => r.Room)
                .Include(r => r.User)
                .ToListAsync();
        }

       


    }
}
