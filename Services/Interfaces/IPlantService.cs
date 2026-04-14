using PlantMed.Models;

namespace PlantMed.Services.Interfaces
{
    public interface IPlantService
    {
        Task<(IEnumerable<Plant> Plants, int TotalRecords)> GetPagedAsync(string? search, string? sort, int page, int pageSize);
        Task<Plant?> GetByIdAsync(int id);
        Task<Plant?> GetDetailsByIdAsync(int id);
        Task<PlantServiceResult> CreateAsync(Plant model, IFormFile? imageFile, int? currentUserId);
        Task<PlantServiceResult> UpdateAsync(int id, Plant model, IFormFile? imageFile, int? currentUserId);
        Task<PlantServiceResult> DeleteAsync(int id, int? currentUserId);
    }
}