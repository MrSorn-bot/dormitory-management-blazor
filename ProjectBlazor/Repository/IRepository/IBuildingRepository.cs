using Microsoft.AspNetCore.Components.Forms;

namespace ProjectBlazor.Repository.IRepository
{
    public interface IBuildingRepository
    {

        public  Task<Building> CreateAsync(Building obj);
        public Task<Building> UpdateAsync(Building obj);
        //public  Task<bool> AddUpdateImagesAsync(Building data, string base64Image);
        public Task<bool> DeleteAsync(int id);
        public Task<Building> GetAsync(int id);
        public Task<IEnumerable<Building>> GetAllAsync();
        public Task<List<string>> SaveImagesAsync(List<(IBrowserFile file, byte[] content)> files);
        Task<bool> IsNameDuplicateAsync(string buildingName, int? id = null);

    }
}
