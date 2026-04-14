using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantMed.Services.Interfaces;

namespace PlantMed.Controllers
{
    [Authorize]
    public class CommentsController : Controller
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int plantId, string content)
        {
            var result = await _commentService.CreateAsync(plantId, CurrentUserId, content);

            TempData[result.Success ? "Success" : "Error"] =
                result.Success ? "Comment added successfully." : result.ErrorMessage;

            return RedirectToAction("Details", "Plants", new { id = plantId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _commentService.DeleteAsync(id, CurrentUserId, User.IsInRole("Admin"));

            if (!result.Success)
            {
                if (result.ErrorMessage == "Comment not found.")
                    return NotFound();

                if (result.ErrorMessage == "You are not allowed to delete this comment.")
                    return Forbid();

                TempData["Error"] = result.ErrorMessage;
                return RedirectToAction("Index", "Plants");
            }

            TempData["Success"] = "Comment removed successfully.";
            return RedirectToAction("Details", "Plants", new { id = result.PlantId });
        }
    }
}