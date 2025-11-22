using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Models.Repositories;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ICategoryRepository _categoryRepository;

        public DashboardController(AppDbContext context, ICategoryRepository categoryRepository)
        {
            _context = context;
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            // Récupérer les catégories avec le nombre de produits selon VOTRE modèle
            var categoriesWithCount = await _context.Categories
                .Include(c => c.Products) // Inclure les produits pour compter
                .Select(c => new CategoryStatsViewModel
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName, // Utiliser CategoryName selon votre modèle
                    ProductCount = c.Products.Count
                })
                .OrderByDescending(c => c.ProductCount)
                .ToListAsync();

            ViewBag.CategoriesStats = categoriesWithCount;
            ViewBag.TotalCategories = categoriesWithCount.Count;
            ViewBag.TotalProducts = categoriesWithCount.Sum(c => c.ProductCount);

            return View();
        }

        public IActionResult Statistics()
        {
            return View();
        }

        public IActionResult Reports()
        {
            return View();
        }
    }

    // ViewModel pour les statistiques des catégories
    public class CategoryStatsViewModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int ProductCount { get; set; }
    }
}