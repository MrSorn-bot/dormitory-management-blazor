
using Microsoft.AspNetCore.Components.Forms;

namespace ProjectBlazor.Repository.IRepository
{
    public interface IRoomTypeRepository
    {
        
            public Task<RoomType> CreateAsync(RoomType obj);
            public Task<RoomType> UpdateAsync(RoomType obj);
            public Task<List<string>> SaveImagesAsync(List<(IBrowserFile file, byte[] content)> files);
            public Task DeleteAsync(int id);
            public Task<RoomType> GetAsync(int id);
            public Task<List<RoomType>> GetAllAsync();
        
    }
}
