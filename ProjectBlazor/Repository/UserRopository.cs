using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjectBlazor.Data;

namespace ProjectBlazor.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _db;

        public UserRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<ApplicationUser> CreateAsync(ApplicationUser user)
        {
            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null)
            {
                _db.Users.Remove(user);
                return (await _db.SaveChangesAsync()) > 0;
            }
            return false;
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllAsync()
        {
            return await _db.Users.ToListAsync();
        }

        public async Task<ApplicationUser?> GetByIdAsync(string id)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<ApplicationUser?> UpdateAsync(ApplicationUser updateUser)
        {
            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Id == updateUser.Id);
            if (existingUser != null)
            {
                existingUser.Prefix = updateUser.Prefix;
                existingUser.FirstName = updateUser.FirstName;
                existingUser.Lastname = updateUser.Lastname;
                existingUser.Age = updateUser.Age;
                existingUser.NationalId = updateUser.NationalId;
                existingUser.Phone = updateUser.Phone;
                existingUser.Address = updateUser.Address;
                existingUser.IsActive = updateUser.IsActive;

                await _db.SaveChangesAsync();
                return existingUser;
            }
            return null;
        }
    }
}
