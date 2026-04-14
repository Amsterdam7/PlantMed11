using Microsoft.EntityFrameworkCore;
using PlantMed.Data;
using PlantMed.Models;
using PlantMed.Models.ViewModels;
using PlantMed.Services.Interfaces;

namespace PlantMed.Services
{
    public class AdminUserService : IAdminUserService
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _activityLogService;

        public AdminUserService(AppDbContext context, ActivityLogService activityLogService)
        {
            _context = context;
            _activityLogService = activityLogService;
        }

        public async Task<(IEnumerable<ApplicationUser> Users, int TotalRecords)> GetPagedAsync(
            string? search, string? role, int page, int pageSize)
        {
            var query = _context.Users
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(u =>
                    u.FullName.Contains(search) ||
                    u.Email.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                query = query.Where(u => u.Role == role);
            }

            query = query.OrderBy(u => u.FullName);

            var totalRecords = await query.CountAsync();

            var users = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (users, totalRecords);
        }

        public async Task<ApplicationUser?> GetByIdAsync(int id)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<AdminUserEditViewModel?> GetEditViewModelAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            return new AdminUserEditViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }

        public async Task<AdminUserServiceResult> UpdateAsync(AdminUserEditViewModel model, int currentAdminId)
        {
            var normalizedEmail = model.Email.Trim().ToLower();

            var user = await _context.Users.FindAsync(model.Id);
            if (user == null)
                return AdminUserServiceResult.Fail("User not found.");

            var emailExists = await _context.Users.AnyAsync(u =>
                u.Email == normalizedEmail && u.Id != model.Id);

            if (emailExists)
                return AdminUserServiceResult.Fail("Email is already used by another account.");

            user.FullName = model.FullName.Trim();
            user.Email = normalizedEmail;
            user.Role = model.Role;

            await _context.SaveChangesAsync();

            await _activityLogService.LogAsync(
                currentAdminId,
                "Edit User",
                $"User '{user.Email}' was updated by admin.");

            return AdminUserServiceResult.Ok(user);
        }

        public async Task<AdminUserServiceResult> DeleteAsync(int id, int currentAdminId)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return AdminUserServiceResult.Fail("User not found.");

            if (user.Id == currentAdminId)
                return AdminUserServiceResult.Fail("You cannot delete your own account.");

            if (user.Role == "Admin")
            {
                var adminCount = await _context.Users.CountAsync(u => u.Role == "Admin");
                if (adminCount <= 1)
                    return AdminUserServiceResult.Fail("You cannot delete the last admin account.");
            }

            var deletedEmail = user.Email;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            await _activityLogService.LogAsync(
                currentAdminId,
                "Delete User",
                $"User '{deletedEmail}' was deleted by admin.");

            return AdminUserServiceResult.Ok();
        }
    }
}