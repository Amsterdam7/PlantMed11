using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantMed.Services.Interfaces;

namespace PlantMed.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index()
        {
            var favorites = await _favoriteService.GetByUserIdAsync(CurrentUserId);
            return View(favorites);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int plantId)
        {
            var result = await _favoriteService.ToggleAsync(CurrentUserId, plantId);

            TempData[result.Success ? "Success" : "Error"] = result.Message;
            return RedirectToAction("Details", "Plants", new { id = plantId });
        }
    }
}