using Microsoft.EntityFrameworkCore;
using ProjectBlazor.Data;
using ProjectBlazor.Repository.IRepository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectBlazor.Repository
{
    public class RoomRepository : IRoomRepository
    {
        private readonly ApplicationDbContext _db;

        public RoomRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Room> CreateAsync(Room room)
        {
            await _db.Rooms.AddAsync(room);
            await _db.SaveChangesAsync();
            return room;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
                return false;

            // ❌ ไม่อนุญาตให้ลบห้องที่ไม่ว่าง
            if (!room.IsAvailable)
                return false;

            _db.Rooms.Remove(room);
            return (await _db.SaveChangesAsync()) > 0;
        }


        public async Task<IEnumerable<Room>> GetAllAsync()
        {
            return await _db.Rooms
                .Include(r => r.Floor)
                .Include(r => r.RoomType)
                .ToListAsync();
        }
        public async Task<Room> GetByIdWithTypeAsync(int id)
        {
            return await _db.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == id);
        }


        public async Task<Room> GetAsync(int id)
        {
            var room = await _db.Rooms
                .Include(r => r.Floor)
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == id);

            return room ?? new Room();
        }

        public async Task<Room> UpdateAsync(Room updatedRoom)
        {
            var existingRoom = await _db.Rooms.FirstOrDefaultAsync(r => r.Id == updatedRoom.Id);
            if (existingRoom != null)
            {
                existingRoom.RoomNumber = updatedRoom.RoomNumber;
                existingRoom.FloorNumber = updatedRoom.FloorNumber;
                existingRoom.FloorId = updatedRoom.FloorId;
                existingRoom.RoomTypeId = updatedRoom.RoomTypeId;
                existingRoom.IsAvailable = updatedRoom.IsAvailable;

                await _db.SaveChangesAsync();
                return existingRoom;
            }
            return updatedRoom;
        }
        public async Task<IEnumerable<Room>> GetAllByBuildingAndFloorAsync(int buildingId, int floorNumber)
        {
            return await _db.Rooms
       .Include(r => r.Floor)
       .Include(r => r.RoomType)
       .Where(r => r.Floor.BuildingId == buildingId && r.FloorNumber == floorNumber)
       .ToListAsync();

        }
        public async Task<IEnumerable<Room>> GetRoomsByFloorIdAsync(int floorId)
        {
            return await _db.Rooms
                .Include(r => r.Floor)
                .Include(r => r.RoomType)
                .Where(r => r.FloorId == floorId)
                .ToListAsync();
        }
        public async Task<IEnumerable<RoomType>> GetRoomTypesAsync()
        {
            return await _db.RoomTypes.ToListAsync();
        }
        public async Task<Room?> GetRoomWithDetailsAsync(int roomId)
        {
            return await _db.Rooms
                .Include(r => r.Floor)
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == roomId);
        }

    }
}
