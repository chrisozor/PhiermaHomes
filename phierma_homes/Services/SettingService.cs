using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using phierma_homes.Data;
using phierma_homes.Enums;
using phierma_homes.Models;
using phierma_homes.Services.Interface;

namespace phierma_homes.Services
{
    public class SettingService : ISettingService
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _context;

        public SettingService(
            IWebHostEnvironment env,
            AppDbContext context)
        {
            _env = env;
            _context = context;
        }

        public async Task<BackgroundImage> AddBackgroundImage(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;

            try
            {
                // Ensure upload directory exists
                var uploadPath = Path.Combine(_env.WebRootPath, "uploads", "backgrounds");

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                // Generate unique file name
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
                var filePath = Path.Combine(uploadPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // Save to DB
                var image = new BackgroundImage
                {
                    ImagePath = "/uploads/backgrounds/" + fileName,
                    CreatedAt = DateTime.UtcNow
                };

                _context.BackgroundImages.Add(image);
                await _context.SaveChangesAsync();

                return image;
            }
            catch (Exception ex)
            {
                // Replace with ILogger in production
                Console.WriteLine($"[Error] Failed to upload background image: {ex.Message}");
                return null;
            }
        }

        public async Task<IEnumerable<BackgroundImage>> GetAllbackgroundImageAsync()
        {
            var query = _context.BackgroundImages.AsQueryable();
            return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        }
    }
}
