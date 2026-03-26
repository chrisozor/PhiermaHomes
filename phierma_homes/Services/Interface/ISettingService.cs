using phierma_homes.Models;

namespace phierma_homes.Services.Interface
{
    public interface ISettingService
    {
        Task<BackgroundImage> AddBackgroundImage(IFormFile imageFile);
        Task<IEnumerable<BackgroundImage>> GetAllbackgroundImageAsync();
    }
}
