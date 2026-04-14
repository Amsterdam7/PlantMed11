using PlantMed.Models;
using PlantMed.Models.ViewModels;

namespace PlantMed.Services.Interfaces
{
    public interface IProfileService
    {
        Task<ApplicationUser?> GetByIdAsync(int userId);
        Task<EditProfileViewModel?> GetEditProfileAsync(int userId);
        Task<ProfileServiceResult> UpdateProfileAsync(int userId, EditProfileViewModel model);
        Task<ProfileServiceResult> ChangePasswordAsync(int userId, ChangePasswordViewModel model);
    }
}