using ProjectBlazor.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProjectBlazor.Data;

namespace ProjectBlazor.Repository
{
    public class FloorRepository : IFloorRepository
    {
        private readonly ApplicationDbContext _db;

        public FloorRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Floor> CreateAsync(Floor obj)
        {
            // ตรวจสอบว่าชั้นนี้มีอยู่แล้วหรือยังในอาคารเดียวกัน
            var exists = await _db.Floors
                .AnyAsync(f => f.BuildingId == obj.BuildingId && f.FloorNumber == obj.FloorNumber);

            if (exists)
            {
                throw new InvalidOperationException($"ชั้นที่ {obj.FloorNumber} มีอยู่แล้วในอาคารนี้");

            }

            await _db.Floors.AddAsync(obj);
            await _db.SaveChangesAsync();
            return obj;
        }


        public async Task DeleteAsync(int id)
        {
            var floor = await _db.Floors
                .Include(f => f.Rooms)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (floor != null)
            {
                if (floor.Rooms?.Count > 0)
                {
                    _db.Rooms.RemoveRange(floor.Rooms);
                }

                _db.Floors.Remove(floor);
                await _db.SaveChangesAsync();
            }
        }
        public async Task<IEnumerable<Floor>> GetByBuildingIdAsync(int buildingId)
        {
            return await _db.Floors
                .Where(f => f.BuildingId == buildingId)
                .OrderBy(f => f.FloorNumber)
                .ToListAsync();
        }
        public async Task<List<Floor>> GetAllAsync()
        {
            return await _db.Floors.ToListAsync();
        }

        public async Task<Floor> GetAsync(int id)
        {
            var obj = await _db.Floors.FirstOrDefaultAsync(f => f.Id == id);
            return obj ?? new Floor();
        }

        public async Task<Floor> UpdateAsync(Floor obj)
        {
            var objFromDb = await _db.Floors.FirstOrDefaultAsync(f => f.Id == obj.Id);
            if (objFromDb != null)
            {
                objFromDb.FloorNumber = obj.FloorNumber;
                objFromDb.RoomCount = obj.RoomCount;
                objFromDb.BuildingId = obj.BuildingId;

                _db.Floors.Update(objFromDb);
                await _db.SaveChangesAsync();
                return objFromDb;
            }
            return obj;
        }

        public async Task<IEnumerable<Floor>> GetFloorsByBuildingIdAsync(int buildingId)
        {
            return await _db.Floors
                .Where(f => f.BuildingId == buildingId)
                .ToListAsync();
        }
        public async Task<int> GetBuildingMaxFloorAsync(int buildingId)
        {
            return await _db.Buildings
                .Where(b => b.Id == buildingId)
                .Select(b => b.NumberOfFloor)
                .FirstOrDefaultAsync();
        }
        public async Task<List<Room>> GetRoomsByBuildingIdAsync(int buildingId)
        {
            return await _db.Rooms
                .Include(r => r.RoomType)
                .Include(r => r.Floor)
                .Where(r => r.Floor.BuildingId == buildingId)
                .ToListAsync();
        }

        public async Task<List<int>> GetUsedFloorNumbersAsync(int buildingId)
        {
            return await _db.Floors
                .Where(f => f.BuildingId == buildingId)
                .Select(f => f.FloorNumber)
                .ToListAsync();
        }
        public async Task<Floor> GetWithRoomsAsync(int floorId)
        {
            return await _db.Floors
                .Include(f => f.Rooms)
                    .ThenInclude(r => r.RoomType)
                .FirstOrDefaultAsync(f => f.Id == floorId);
        }
        public async Task<int> GetRoomCountForFloorAsync(int floorId)
        {
            return await _db.Rooms
                .Where(r => r.FloorId == floorId)
                .CountAsync();
        }
        public async Task<Floor> GetByIdAsync(int id)
        {
            return await _db.Floors.FirstOrDefaultAsync(f => f.Id == id);
        }
        // FloorRepository.cs
        public async Task<int> GetCreatedRoomCountByFloorIdAsync(int floorId)
        {
            return await _db.Rooms.CountAsync(r => r.FloorId == floorId);
        }
        public async Task<List<Floor>> GetFloorsWithRoomsByBuildingIdAsync(int buildingId)
        {
            return await _db.Floors
                .Include(f => f.Rooms)
                .Where(f => f.BuildingId == buildingId)
                .OrderBy(f => f.FloorNumber)
                .ToListAsync();
        }
       

    }
}
