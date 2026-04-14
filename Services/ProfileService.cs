using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PlantMed.Data;
using PlantMed.Models;
using PlantMed.Models.ViewModels;
using PlantMed.Services.Interfaces;

namespace PlantMed.Services
{
    public class ProfileService : IProfileService
    {
        private readonly AppDbContext _context;
        private readonly FileUploadService _fileUploadService;
        private readonly ActivityLogService _activityLogService;
        private readonly PasswordHasher<ApplicationUser> _passwordHasher = new();

        public ProfileService(
            AppDbContext context,
            FileUploadService fileUploadService,
            ActivityLogService activityLogService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
            _activityLogService = activityLogService;
        }

        public async Task<ApplicationUser?> GetByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<EditProfileViewModel?> GetEditProfileAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return null;

            return new EditProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email
            };
        }

        public async Task<ProfileServiceResult> UpdateProfileAsync(int userId, EditProfileViewModel model)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return ProfileServiceResult.Fail("User not found.");

            var normalizedEmail = model.Email.Trim().ToLower();

            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == normalizedEmail && u.Id != user.Id);

            if (emailExists)
                return ProfileServiceResult.Fail("Email is already used by another account.");

            user.FullName = model.FullName.Trim();
            user.Email = normalizedEmail;

            if (model.ProfileImage != null)
            {
                var oldImagePath = user.ProfileImagePath;

                var uploadResult = await _fileUploadService.SaveImageAsync(model.ProfileImage, "profiles");
                if (!uploadResult.Success)
                    return ProfileServiceResult.Fail(uploadResult.ErrorMessage ?? "Image upload failed.");

                user.ProfileImagePath = uploadResult.FilePath;
                _fileUploadService.DeleteFile(oldImagePath);
            }

            await _context.SaveChangesAsync();

            await _activityLogService.LogAsync(
                user.Id,
                "Update Profile",
                $"Profile was updated for '{user.Email}'.");

            return ProfileServiceResult.Ok(user);
        }

        public async Task<ProfileServiceResult> ChangePasswordAsync(int userId, ChangePasswordViewModel model)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return ProfileServiceResult.Fail("User not found.");

            var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.CurrentPassword);
            if (verify == PasswordVerificationResult.Failed)
                return ProfileServiceResult.Fail("Current password is incorrect.");

            user.PasswordHash = _passwordHasher.HashPassword(user, model.NewPassword);

            await _context.SaveChangesAsync();

            await _activityLogService.LogAsync(
                user.Id,
                "Change Password",
                $"Password was changed for '{user.Email}'.");

            return ProfileServiceResult.Ok(user);
        }
    }
}