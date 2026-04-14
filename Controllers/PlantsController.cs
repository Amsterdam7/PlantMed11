using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantMed.Data;
using PlantMed.Models;
using PlantMed.Services;

namespace PlantMed.Controllers
{
    public class PlantsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly FileUploadService _fileUploadService;
        private readonly ActivityLogService _activityLogService;

        public PlantsController(
            AppDbContext context,
            FileUploadService fileUploadService,
            ActivityLogService activityLogService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
            _activityLogService = activityLogService;
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }

        public async Task<IActionResult> Index(string? search, string? sort, int page = 1)
        {
            const int pageSize = 6;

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

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.Search = search;
            ViewBag.Sort = sort;

            return View(plants);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plant = await _context.Plants
                .AsNoTracking()
                .Include(p => p.Comments)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plant == null) return NotFound();
            return View(plant);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Plant model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(model);

            if (imageFile != null)
            {
                var uploadResult = await _fileUploadService.SaveImageAsync(imageFile, "plants");
                if (!uploadResult.Success)
                {
                    ModelState.AddModelError("ImagePath", uploadResult.ErrorMessage!);
                    return View(model);
                }

                model.ImagePath = uploadResult.FilePath;
            }

            _context.Plants.Add(model);
            await _context.SaveChangesAsync();

            var currentUserId = GetCurrentUserId();
            if (currentUserId.HasValue)
            {
                await _activityLogService.LogAsync(
                    currentUserId.Value,
                    "Create Plant",
                    $"Plant '{model.PlantName}' was created."
                );
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var plant = await _context.Plants.FindAsync(id);
            if (plant == null) return NotFound();
            return View(plant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Plant model, IFormFile? imageFile)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var plant = await _context.Plants.FindAsync(id);
            if (plant == null) return NotFound();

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
                {
                    ModelState.AddModelError("ImagePath", uploadResult.ErrorMessage!);
                    return View(model);
                }

                plant.ImagePath = uploadResult.FilePath;
                _fileUploadService.DeleteFile(oldImagePath);
            }

            await _context.SaveChangesAsync();

            var currentUserId = GetCurrentUserId();
            if (currentUserId.HasValue)
            {
                await _activityLogService.LogAsync(
                    currentUserId.Value,
                    "Edit Plant",
                    $"Plant '{plant.PlantName}' was updated."
                );
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var plant = await _context.Plants.FindAsync(id);
            if (plant == null) return NotFound();
            return View(plant);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var plant = await _context.Plants.FindAsync(id);
            if (plant == null) return NotFound();

            var plantName = plant.PlantName;

            _fileUploadService.DeleteFile(plant.ImagePath);

            _context.Plants.Remove(plant);
            await _context.SaveChangesAsync();

            var currentUserId = GetCurrentUserId();
            if (currentUserId.HasValue)
            {
                await _activityLogService.LogAsync(
                    currentUserId.Value,
                    "Delete Plant",
                    $"Plant '{plantName}' was deleted."
                );
            }

            return RedirectToAction(nameof(Index));
        }
    }
}