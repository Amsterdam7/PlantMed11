using PlantMed.Models;
using PlantMed.Models.ViewModels;

namespace PlantMed.Services.Interfaces
{
    public interface IAdminUserService
    {
        Task<(IEnumerable<ApplicationUser> Users, int TotalRecords)> GetPagedAsync(
            string? search, string? role, int page, int pageSize);

        Task<ApplicationUser?> GetByIdAsync(int id);
        Task<AdminUserEditViewModel?> GetEditViewModelAsync(int id);
        Task<AdminUserServiceResult> UpdateAsync(AdminUserEditViewModel model, int currentAdminId);
        Task<AdminUserServiceResult> DeleteAsync(int id, int currentAdminId);
    }
}