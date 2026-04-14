using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantMed.Models;
using PlantMed.Services.Interfaces;

namespace PlantMed.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly IArticleService _articleService;

        public ArticlesController(IArticleService articleService)
        {
            _articleService = articleService;
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var articles = await _articleService.GetAllAsync(search);
            return View(articles);
        }

        public async Task<IActionResult> Details(int id)
        {
            var article = await _articleService.GetByIdAsync(id);
            if (article == null) return NotFound();

            return View(article);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Article model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _articleService.CreateAsync(model, imageFile, GetCurrentUserId());
            if (!result.Success)
            {
                ModelState.AddModelError("ImagePath", result.ErrorMessage!);
                return View(model);
            }

            TempData["Success"] = "Article created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var article = await _articleService.GetByIdAsync(id);
            if (article == null) return NotFound();

            return View(article);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Article model, IFormFile? imageFile)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var result = await _articleService.UpdateAsync(id, model, imageFile, GetCurrentUserId());
            if (!result.Success)
            {
                if (result.ErrorMessage == "Article not found.")
                    return NotFound();

                ModelState.AddModelError("ImagePath", result.ErrorMessage!);
                return View(model);
            }

            TempData["Success"] = "Article updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var article = await _articleService.GetByIdAsync(id);
            if (article == null) return NotFound();

            return View(article);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _articleService.DeleteAsync(id, GetCurrentUserId());
            if (!result.Success)
            {
                if (result.ErrorMessage == "Article not found.")
                    return NotFound();
            }

            TempData["Success"] = "Article deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}