using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantMed.Models.ViewModels;
using PlantMed.Services.Interfaces;

namespace PlantMed.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminUserService _adminUserService;

        public AdminController(IAdminUserService adminUserService)
        {
            _adminUserService = adminUserService;
        }

        private int CurrentAdminId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index(string? search, string? role, int page = 1)
        {
            const int pageSize = 10;

            var (users, totalRecords) = await _adminUserService.GetPagedAsync(search, role, page, pageSize);

            ViewBag.Search = search;
            ViewBag.Role = role;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            return View(users);
        }

        public async Task<IActionResult> UserDetails(int id)
        {
            var user = await _adminUserService.GetByIdAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        public async Task<IActionResult> EditUser(int id)
        {
            var vm = await _adminUserService.GetEditViewModelAsync(id);
            if (vm == null) return NotFound();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(AdminUserEditViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _adminUserService.UpdateAsync(model, CurrentAdminId);

            if (!result.Success)
            {
                if (result.ErrorMessage == "User not found.")
                    return NotFound();

                if (result.ErrorMessage == "Email is already used by another account.")
                {
                    ModelState.AddModelError("Email", result.ErrorMessage);
                    return View(model);
                }

                TempData["Error"] = result.ErrorMessage;
                return View(model);
            }

            TempData["Success"] = "User updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _adminUserService.GetByIdAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUserConfirmed(int id)
        {
            var result = await _adminUserService.DeleteAsync(id, CurrentAdminId);

            if (!result.Success)
            {
                if (result.ErrorMessage == "User not found.")
                    return NotFound();

                TempData["Error"] = result.ErrorMessage;
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "User deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}