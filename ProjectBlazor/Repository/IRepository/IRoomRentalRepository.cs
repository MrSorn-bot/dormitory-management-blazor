namespace ProjectBlazor.Repository.IRepository
{
    public interface IRoomRentalRepository
    {
        public Task<RoomRental> Create(RoomRental roomRental);

        public Task<RoomRental> Update(RoomRental roomRental);
        public Task<bool> Delete(int Id);
        public Task<RoomRental> Get(int Id);
        public Task<List<RoomRental>> GetAll();
        
    }
}
