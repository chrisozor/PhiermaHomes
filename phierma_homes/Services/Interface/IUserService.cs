using phierma_homes.Models;

namespace phierma_homes.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserProfile>> GetAllAsync();
        Task<UserProfile?> GetByIdAsync(int id);
        Task<UserProfile> CreateAsync(UserProfile product);
        Task<UserProfile> UpdateAsync(UserProfile product);
        Task<bool> DeleteAsync(int id);

    }
}
