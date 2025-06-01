namespace ProjectBlazor.Repository.IRepository
{
    public interface IRoomRepository
    {

        public Task<Room> CreateAsync(Room room);
        public Task<Room> UpdateAsync(Room updatedRoom);
        public Task<bool> DeleteAsync(int id);
        public Task<Room> GetAsync(int id);
        public Task<IEnumerable<Room>> GetAllAsync();
        public Task<IEnumerable<Room>> GetAllByBuildingAndFloorAsync(int buildingId, int floorNumber);
        Task<IEnumerable<Room>> GetRoomsByFloorIdAsync(int floorId);
        Task<IEnumerable<RoomType>> GetRoomTypesAsync(); // <-- เพิ่มตรงนี้
        public Task<Room> GetByIdWithTypeAsync(int id);
    }
}
