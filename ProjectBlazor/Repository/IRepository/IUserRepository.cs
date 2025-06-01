namespace ProjectBlazor.Repository.IRepository
{
    public interface IUserRepository
    {
        Task<ApplicationUser> CreateAsync(ApplicationUser user);
        Task<bool> DeleteAsync(string id);
        Task<IEnumerable<ApplicationUser>> GetAllAsync();
        Task<ApplicationUser?> GetByIdAsync(string id);
        Task<ApplicationUser?> UpdateAsync(ApplicationUser updateUser);
    }
}
