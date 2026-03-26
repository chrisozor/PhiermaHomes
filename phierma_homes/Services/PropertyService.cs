using Microsoft.EntityFrameworkCore;
using phierma_homes.Data;
using phierma_homes.Enums;
using phierma_homes.Models;
using phierma_homes.Services.Interface;
using System;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;
using static System.Net.Mime.MediaTypeNames;

namespace phierma_homes.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;


        public PropertyService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        //public async Task<PropertiesViewModel> GetAllAsync(string keyword, int page = 1, int pageSize = 2, ListingType? ListingType = null, string location = null, decimal? maxPrice = null, string type = null, string title = null, string propertyRef = null)
        //{
        //    var query = _context.Property.Include(p => p.MediaFiles).AsQueryable();

        //    if (!string.IsNullOrWhiteSpace(keyword))
        //    {
        //        query = query.Where(p =>
        //            p.Name.Contains(keyword) ||
        //            p.Title.Contains(keyword) ||
        //            p.Description.Contains(keyword) ||
        //            p.Location.Contains(keyword) ||
        //            p.Type.Contains(keyword) ||
        //            p.PropertyRef.Contains(keyword)
        //        );
        //    }

        //    if (ListingType != null)
        //        query = query.Where(p => p.ListingType == ListingType);
        //    if (!string.IsNullOrWhiteSpace(location))
        //        query = query.Where(p => p.Location.Contains(location));
        //    if (maxPrice.HasValue)
        //        query = query.Where(p => p.Price <= maxPrice);
        //    if (!string.IsNullOrWhiteSpace(title))
        //        query = query.Where(p => p.Title == title);
        //    if (!string.IsNullOrWhiteSpace(type))
        //        query = query.Where(p => p.Type == type);
        //    if (!string.IsNullOrWhiteSpace(propertyRef))
        //        query = query.Where(p => p.PropertyRef == propertyRef);

        //    var totalProperties = await query.CountAsync();

        //    var paginated = await query
        //        .OrderByDescending(p => p.CreatedAt)
        //        .Skip((page - 1) * pageSize)
        //        .Take(pageSize)
        //        .ToListAsync();

        //    var vm = new PropertiesViewModel
        //    {
        //        Properties = paginated,
        //        backgroundImages = await _context.BackgroundImages.ToListAsync(),
        //        SweetDeals = await _context.Property
        //            .Include(p => p.MediaFiles)
        //            .Where(p => p.IsSweetDeal)
        //            .ToListAsync(),
        //        CurrentPage = page,
        //        TotalPages = (int)Math.Ceiling(totalProperties / (double)pageSize)
        //    };

        //    return vm;
        //}

        public async Task<PropertiesViewModel> GetAllAsync(
            string keyword,
            int page = 1,
            int pageSize = 2,
            ListingType? listingType = null,
            string location = null,
            decimal? maxPrice = null,
            string type = null,
            string title = null,
            string propertyRef = null)
        {
            var query = _context.Property.Include(p => p.MediaFiles).AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(p =>
                    p.Name.Contains(keyword) ||
                    p.Title.Contains(keyword) ||
                    p.Description.Contains(keyword) ||
                    p.Location.Contains(keyword) ||
                    p.Type.Contains(keyword) ||
                    p.PropertyRef.Contains(keyword)
                );

            if (listingType != null)
                query = query.Where(p => p.ListingType == listingType);
            if (!string.IsNullOrWhiteSpace(location))
                query = query.Where(p => p.Location.Contains(location));
            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice);
            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(p => p.Title == title);
            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(p => p.Type == type);
            if (!string.IsNullOrWhiteSpace(propertyRef))
                query = query.Where(p => p.PropertyRef == propertyRef);

            var totalProperties = await query.CountAsync();

            var paginated = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Fetch background images and sweet deals sequentially to avoid DbContext concurrency issues
            var backgroundImages = await _context.BackgroundImages.ToListAsync();
            var sweetDeals = await _context.Property
                .Include(p => p.MediaFiles)
                .Where(p => p.IsSweetDeal)
                .ToListAsync();

            var vm = new PropertiesViewModel
            {
                Properties = paginated,
                backgroundImages = backgroundImages,
                SweetDeals = sweetDeals,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalProperties / (double)pageSize)
            };

            return vm;
        }




        public async Task<IEnumerable<Properties>> GetAllAsync(ListingType? listingType = null)
        {
            var query = _context.Property
                                .Include(p => p.MediaFiles)
                                .AsQueryable();

            // Apply filter only if a specific type is provided
            if (listingType.HasValue)
            {
                query = query.Where(p => p.ListingType == listingType.Value);
            }

            return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        }


        public async Task<Properties?> GetByIdAsync(int id)
        {
            return await _context.Property
                .Include(p => p.MediaFiles)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PropertiesViewModel?> GetdescriptionByIdAsync(int id)
        {
            var vm = await _context.Property
                .Include(p => p.MediaFiles)
                .FirstOrDefaultAsync(p => p.Id == id);

            var pvm = new PropertiesViewModel
            {
                property = vm,
            };

            return pvm;
        }

        public async Task<Properties> CreateAsync(Properties model, List<IFormFile> Images)
        {
            try
            {
                // Ensure upload directory exists
                string basePath = Path.Combine(_env.WebRootPath, "uploads", "properties");
                if (!Directory.Exists(basePath))
                    Directory.CreateDirectory(basePath);

                // Create property object with empty media list
                var property = new Properties
                {
                    Title = model.Title,
                    PropertyRef = GenerateRef(),
                    Type = model.Type,
                    Name = model.Name,
                    Location = model.Location,
                    Description = model.Description,
                    Price = model.Price,
                    Bedrooms = model.Bedrooms,
                    Bathrooms = model.Bathrooms,
                    AreaSqm = model.AreaSqm,
                    Gym = model.Gym,
                    Cinema = model.Cinema,
                    SwimmingPool = model.SwimmingPool,
                    ListingType = model.ListingType,
                    videolink = model.videolink,
                    MediaFiles = new List<Files>()
                };

                // Process uploaded files
                string propertyFolder = Path.Combine(basePath, Guid.NewGuid().ToString());
                Directory.CreateDirectory(propertyFolder);

                foreach (var file in Images)
                {
                    if (file != null && file.Length > 0)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        string filePath = Path.Combine(propertyFolder, fileName);

                        // Save to file system
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        string relativePath = Path.Combine("/uploads/properties", Path.GetFileName(propertyFolder), fileName)
                            .Replace("\\", "/");

                        property.MediaFiles.Add(new Files
                        {
                            Name = Path.GetFileName(file.FileName),
                            FileUrl = relativePath,
                            MediaType = file.ContentType.StartsWith("image") ? "Image" : "Video"
                        });
                    }
                }

                // Save to DB (one transaction)
                _context.Property.Add(property);
                await _context.SaveChangesAsync();

                return property;
            }
            catch (Exception ex)
            {
                // Log the error (replace with your own logger)
                Console.WriteLine($"[Error] Failed to create property: {ex.Message}");
                return null;
            }
        }


        public async Task<Properties?> UpdateAsync(Properties model, List<IFormFile>? newFiles)
        {
            try
            {
                // Fetch existing property with its media files
                var property = await _context.Property
                    .Include(p => p.MediaFiles)
                    .FirstOrDefaultAsync(p => p.Id == model.Id);

                if (property == null)
                    return null;

                // Update main property fields
                property.Title = model.Title;
                property.Type = model.Type;
                property.Name = model.Name;
                property.Location = model.Location;
                property.Description = model.Description;
                property.Price = model.Price;
                property.Bedrooms = model.Bedrooms;
                property.Bathrooms = model.Bathrooms;
                property.AreaSqm = model.AreaSqm;
                property.Gym = model.Gym;
                property.Cinema = model.Cinema;
                property.SwimmingPool = model.SwimmingPool;
                property.ListingType = model.ListingType;
                property.IsSweetDeal = model.IsSweetDeal;
                property.videolink = model.videolink;
                property.UpdatedAt = DateTime.Now;

                // Base folder for uploads
                string basePath = Path.Combine(_env.WebRootPath, "uploads", "properties");
                if (!Directory.Exists(basePath))
                    Directory.CreateDirectory(basePath);

                // ✅ Delete old media files (both DB + physical)
                if (property.MediaFiles != null && property.MediaFiles.Any())
                {
                    foreach (var file in property.MediaFiles)
                    {
                        string oldFilePath = Path.Combine(_env.WebRootPath, file.FileUrl.TrimStart('/').Replace("/", "\\"));
                        if (File.Exists(oldFilePath))
                            File.Delete(oldFilePath);
                    }

                    _context.Files.RemoveRange(property.MediaFiles);
                    property.MediaFiles.Clear();
                }

                // ✅ Process new uploads (if any)
                if (newFiles != null && newFiles.Any())
                {
                    string propertyFolder = Path.Combine(basePath, Guid.NewGuid().ToString());
                    Directory.CreateDirectory(propertyFolder);
                    property.MediaFiles = new List<Files>();

                    foreach (var file in newFiles)
                    {
                        if (file != null && file.Length > 0)
                        {
                            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            string filePath = Path.Combine(propertyFolder, fileName);

                            // Save to filesystem
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            // Relative URL for web access
                            string relativePath = Path.Combine("/uploads/properties", Path.GetFileName(propertyFolder), fileName)
                                .Replace("\\", "/");

                            property.MediaFiles.Add(new Files
                            {
                                Name = Path.GetFileName(file.FileName),
                                FileUrl = relativePath,
                                MediaType = file.ContentType.StartsWith("image") ? "Image" : "Video"
                            });
                        }
                    }
                }

                // ✅ Save all changes
                await _context.SaveChangesAsync();
                return property;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Failed to edit property: {ex.Message}");
                return null;
            }
        }


        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                // Get property with related files
                var property = await _context.Property
                    .Include(p => p.MediaFiles)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (property == null)
                {
                    return false;
                }

                // Get the folder name from any of the FileUrls
                // Example: /uploads/properties/3f2a3d4a-.../image1.jpg
                var firstFile = property.MediaFiles.FirstOrDefault();
                if (firstFile != null)
                {
                    var relativeFolder = Path.GetDirectoryName(firstFile.FileUrl)
                        ?.Replace("\\", "/"); // Normalize slashes

                    if (!string.IsNullOrEmpty(relativeFolder))
                    {
                        var fullFolderPath = Path.Combine(_env.WebRootPath, relativeFolder.TrimStart('/'));

                        if (Directory.Exists(fullFolderPath))
                        {
                            Directory.Delete(fullFolderPath, true); // 🔥 Deletes entire folder
                        }
                    }
                }

                // Remove files and property from DB
                _context.Files.RemoveRange(property.MediaFiles);
                _context.Property.Remove(property);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Delete property failed: {ex.Message}");
                return false;
            }
        }



        public static string GenerateRef(int length = 5)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public async Task<PropertiesViewModel> GetAllPropertyAsync(int page = 1, int pageSize = 10)
        {
            var totalProperties = await _context.Property.CountAsync();

            // Fetch only the page we need, include MediaFiles
            var paginated = await _context.Property
                                          .Include(p => p.MediaFiles)
                                          .OrderByDescending(p => p.CreatedAt)
                                          .Skip((page - 1) * pageSize)
                                          .Take(pageSize)
                                          .ToListAsync();

            var vm = new PropertiesViewModel
            {
                Properties = paginated,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalProperties / (double)pageSize)
            };

            return vm;
        }
    }
}
