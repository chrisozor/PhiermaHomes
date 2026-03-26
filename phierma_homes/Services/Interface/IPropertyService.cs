using phierma_homes.Enums;
using phierma_homes.Models;

namespace phierma_homes.Services.Interface
{
    public interface IPropertyService
    {
        Task<PropertiesViewModel> GetAllPropertyAsync(int page = 1, int pageSize = 2);
        Task<PropertiesViewModel> GetAllAsync(string keyword, int page = 1, int pageSize = 2, ListingType? ListingType = null, string location = null, decimal? maxPrice = null, string type = null, string title = null, string propertyRef = null);
        Task<Properties?> GetByIdAsync(int id);
        Task<PropertiesViewModel?> GetdescriptionByIdAsync(int id);
        Task<Properties> CreateAsync(Properties product, List<IFormFile> files);
        Task<Properties> UpdateAsync(Properties product, List<IFormFile>? newFiles);
        Task<bool> DeleteAsync(int id);
    }
}
