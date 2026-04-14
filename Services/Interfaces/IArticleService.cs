using PlantMed.Models;
using PlantMed.Models.ViewModels.ServiceResults;

namespace PlantMed.Services.Interfaces
{
    public interface IArticleService
    {
        Task<IEnumerable<Article>> GetAllAsync(string? search);
        Task<Article?> GetByIdAsync(int id);
        Task<ArticleServiceResult> CreateAsync(Article model, IFormFile? imageFile, int? currentUserId);
        Task<ArticleServiceResult> UpdateAsync(int id, Article model, IFormFile? imageFile, int? currentUserId);
        Task<ArticleServiceResult> DeleteAsync(int id, int? currentUserId);
    }
}