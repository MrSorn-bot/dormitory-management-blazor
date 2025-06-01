namespace ProjectBlazor.Repository
{
    public interface IRentalRequestRepository
    {
        Task<RentalRequest> CreateAsync(RentalRequest request);
        Task<RentalRequest> GetByIdAsync(int id);
        Task<List<RentalRequest>> GetAllAsync();
        Task<IEnumerable<RentalRequest>> GetAllWithRoomAndUserAsync();
        Task<IEnumerable<RentalRequest>> GetByUserAsync(string userId);
        //Task<List<RentalRequest>> GetByUserIdAsync(string userId); // อันนี้อาจไม่ต้องมีก็ได้
        Task<bool> ApproveAsync(int requestId);
        Task<bool> RejectAsync(int requestId, string? adminNote = null);
        Task<bool> DeleteAsync(int id);
    }

}