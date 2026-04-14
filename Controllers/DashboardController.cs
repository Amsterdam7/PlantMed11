using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantMed.Data;
using PlantMed.Models.ViewModels;

namespace PlantMed.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.DbName = _context.Database.GetDbConnection().Database;
            var vm = new DashboardViewModel
            {
                TotalPlants = await _context.Plants.CountAsync(),
                TotalArticles = await _context.Articles.CountAsync(),
                TotalUsers = await _context.Users.CountAsync(),
                TotalComments = await _context.Comments.CountAsync()
            };

            return View(vm);
        }
    }
}
