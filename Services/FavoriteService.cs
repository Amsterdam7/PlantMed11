using Microsoft.EntityFrameworkCore;
using PlantMed.Data;
using PlantMed.Models;
using PlantMed.Services.Interfaces;

namespace PlantMed.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly AppDbContext _context;

        public FavoriteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Favorite>> GetByUserIdAsync(int userId)
        {
            return await _context.Favorites
                .AsNoTracking()
                .Include(f => f.Plant)
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<FavoriteServiceResult> ToggleAsync(int userId, int plantId)
        {
            var existing = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.PlantId == plantId);

            if (existing == null)
            {
                _context.Favorites.Add(new Favorite
                {
                    UserId = userId,
                    PlantId = plantId,
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                return FavoriteServiceResult.Ok("Plant added to favorites.");
            }

            _context.Favorites.Remove(existing);
            await _context.SaveChangesAsync();

            return FavoriteServiceResult.Ok("Plant removed from favorites.");
        }
    }
}