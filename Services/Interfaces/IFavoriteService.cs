using PlantMed.Models;

namespace PlantMed.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<IEnumerable<Favorite>> GetByUserIdAsync(int userId);
        Task<FavoriteServiceResult> ToggleAsync(int userId, int plantId);
    }
}