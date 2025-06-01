
using Microsoft.AspNetCore.Components.Forms;

namespace ProjectBlazor.Repository.IRepository
{
    public interface IFloorRepository
    {

        Task<Floor> CreateAsync(Floor obj);
        Task DeleteAsync(int id);
        Task<IEnumerable<Floor>> GetByBuildingIdAsync(int buildingId);
        Task<List<Floor>> GetAllAsync();
        Task<Floor> GetAsync(int id);
        Task<Floor> UpdateAsync(Floor obj);
        Task<IEnumerable<Floor>> GetFloorsByBuildingIdAsync(int buildingId);
        Task<int> GetBuildingMaxFloorAsync(int buildingId);
        Task<List<Room>> GetRoomsByBuildingIdAsync(int buildingId);
        Task<List<int>> GetUsedFloorNumbersAsync(int buildingId);

        // ✅ เพิ่ม method นี้เข้าไป
        Task<Floor> GetByIdAsync(int id);
        // IFloorRepository.cs
        Task<int> GetCreatedRoomCountByFloorIdAsync(int floorId);

        Task<Floor> GetWithRoomsAsync(int floorId);
    }
}
