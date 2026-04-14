using Microsoft.EntityFrameworkCore;
using PlantMed.Data;
using PlantMed.Models;
using PlantMed.Services.Interfaces;

namespace PlantMed.Services
{
    public class PlantService : IPlantService
    {
        private readonly AppDbContext _context;
        private readonly FileUploadService _fileUploadService;
        private readonly ActivityLogService _activityLogService;

        public PlantService(
            AppDbContext context,
            FileUploadService fileUploadService,
            ActivityLogService activityLogService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
            _activityLogService = activityLogService;
        }

        public async Task<(IEnumerable<Plant> Plants, int TotalRecords)> GetPagedAsync(
            string? search, string? sort, int page, int pageSize)
        {
            var query = _context.Plants
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.PlantName.Contains(search) ||
                    p.ScientificName.Contains(search) ||
                    p.Family.Contains(search));
            }

            query = sort switch
            {
                "name_desc" => query.OrderByDescending(p => p.PlantName),
                "family" => query.OrderBy(p => p.Family),
                "family_desc" => query.OrderByDescending(p => p.Family),
                _ => query.OrderBy(p => p.PlantName)
            };

            var totalRecords = await query.CountAsync();

            var plants = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (plants, totalRecords);
        }

        public async Task<Plant?> GetByIdAsync(int id)
        {
            return await _context.Plants.FindAsync(id);
        }

        public async Task<Plant?> GetDetailsByIdAsync(int id)
        {
            return await _context.Plants
                .AsNoTracking()
                .Include(p => p.Comments)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PlantServiceResult> CreateAsync(Plant model, IFormFile? imageFile, int? currentUserId)
        {
            if (imageFile != null)
            {
                var uploadResult = await _fileUploadService.SaveImageAsync(imageFile, "plants");
                if (!uploadResult.Success)
                    return PlantServiceResult.Fail(uploadResult.ErrorMessage ?? "Image upload failed.");

                model.ImagePath = uploadResult.FilePath;
            }

            _context.Plants.Add(model);
            await _context.SaveChangesAsync();

            if (currentUserId.HasValue)
            {
                await _activityLogService.LogAsync(
                    currentUserId.Value,
                    "Create Plant",
                    $"Plant '{model.PlantName}' was created.");
            }

            return PlantServiceResult.Ok();
        }

        public async Task<PlantServiceResult> UpdateAsync(int id, Plant model, IFormFile? imageFile, int? currentUserId)
        {
            var plant = await _context.Plants.FindAsync(id);
            if (plant == null)
                return PlantServiceResult.Fail("Plant not found.");

            plant.PlantName = model.PlantName;
            plant.ScientificName = model.ScientificName;
            plant.Family = model.Family;
            plant.Description = model.Description;
            plant.MedicinalUses = model.MedicinalUses;
            plant.PreparationMethod = model.PreparationMethod;
            plant.CultivationTips = model.CultivationTips;
            plant.HarvestingGuide = model.HarvestingGuide;
            plant.EthicalSourcingInfo = model.EthicalSourcingInfo;
            plant.IsPublished = model.IsPublished;

            if (imageFile != null)
            {
                var oldImagePath = plant.ImagePath;

                var uploadResult = await _fileUploadService.SaveImageAsync(imageFile, "plants");
                if (!uploadResult.Success)
                    return PlantServiceResult.Fail(uploadResult.ErrorMessage ?? "Image upload failed.");

                plant.ImagePath = uploadResult.FilePath;
                _fileUploadService.DeleteFile(oldImagePath);
            }

            await _context.SaveChangesAsync();

            if (currentUserId.HasValue)
            {
                await _activityLogService.LogAsync(
                    currentUserId.Value,
                    "Edit Plant",
                    $"Plant '{plant.PlantName}' was updated.");
            }

            return PlantServiceResult.Ok();
        }

        public async Task<PlantServiceResult> DeleteAsync(int id, int? currentUserId)
        {
            var plant = await _context.Plants.FindAsync(id);
            if (plant == null)
                return PlantServiceResult.Fail("Plant not found.");

            var plantName = plant.PlantName;

            _fileUploadService.DeleteFile(plant.ImagePath);

            _context.Plants.Remove(plant);
            await _context.SaveChangesAsync();

            if (currentUserId.HasValue)
            {
                await _activityLogService.LogAsync(
                    currentUserId.Value,
                    "Delete Plant",
                    $"Plant '{plantName}' was deleted.");
            }

            return PlantServiceResult.Ok();
        }
    }
}