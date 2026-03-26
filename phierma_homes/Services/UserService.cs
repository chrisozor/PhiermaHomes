using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using phierma_homes.Data;
using phierma_homes.Models;
using phierma_homes.Services.Interface;

namespace phierma_homes.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public UserService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<UserProfile?> CreateAsync(UserProfile model)
        {
            try
            {

                var user = new UserProfile
                {
                    Name = model.Name,
                    Phone = model.Phone,
                    Email = model.Email,
                    Address = model.Address,
                    Role = model.Role,
                    Description = model.Description
                };

                var hasher = new PasswordHasher<UserProfile>();
                user.PasswordHash = hasher.HashPassword(user, model.Password);



                // Save image file to wwwroot/uploads/users
                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "users");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(stream);
                    }

                    user.ImagePath = "/uploads/users/" + uniqueFileName;
                }

                // Save user to database
                _context.UserProfile.Add(user);
                await _context.SaveChangesAsync();

                return user; // success
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Failed to create user: {ex.Message}");
                return null;
            }
        }


        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var user = await _context.UserProfile.FindAsync(id);
                if (user == null)
                    return false;

                // ✅ Delete image from wwwroot if it exists
                if (!string.IsNullOrEmpty(user.ImagePath))
                {
                    var imagePath = Path.Combine(_env.WebRootPath, user.ImagePath.TrimStart('/').Replace("/", "\\"));
                    if (File.Exists(imagePath))
                    {
                        File.Delete(imagePath);
                    }
                }

                // ✅ Remove user from DB
                _context.UserProfile.Remove(user);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error deleting user: {ex.Message}");
                return false;
            }
        }


        public async Task<UserProfile?> UpdateAsync(UserProfile model)
        {
            try
            {
                var existingUser = await _context.UserProfile.FindAsync(model.Id);
                if (existingUser == null)
                    return null;

                // ✅ Update basic info
                existingUser.Name = model.Name;
                existingUser.Phone = model.Phone;
                existingUser.Email = model.Email;
                existingUser.Address = model.Address;
                existingUser.Role = model.Role;
                existingUser.Description = model.Description;
                existingUser.UpdatedAt = DateTime.Now;

                // ✅ If new image uploaded, replace old image
                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    // Delete old image
                    if (!string.IsNullOrEmpty(existingUser.ImagePath))
                    {
                        var oldImagePath = Path.Combine(_env.WebRootPath, existingUser.ImagePath.TrimStart('/').Replace("/", "\\"));
                        if (File.Exists(oldImagePath))
                        {
                            File.Delete(oldImagePath);
                        }
                    }

                    // Save new image
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "users");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.ImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(stream);
                    }

                    existingUser.ImagePath = "/uploads/users/" + uniqueFileName;
                }

                _context.UserProfile.Update(existingUser);
                await _context.SaveChangesAsync();

                return existingUser;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error updating user: {ex.Message}");
                return null;
            }
        }


        public async Task<IEnumerable<UserProfile>> GetAllAsync()
        {
            return await _context.UserProfile
                                 .OrderByDescending(p => p.CreatedAt)
                                 .ToListAsync();
        }

        public async Task<UserProfile?> GetByIdAsync(int id)
        {
            return await _context.UserProfile.FindAsync(id);
        }
    }
}
