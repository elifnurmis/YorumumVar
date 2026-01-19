using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosmeticReviewApp.Data;
using CosmeticReviewApp.Models;
using System.Diagnostics;

namespace CosmeticReviewApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {

            var products = await _context.Products
                .Include(p => p.Reviews.Where(r => r.Status == ApprovalStatus.Approved))
                .OrderByDescending(p => p.CreatedAt)
                .Take(6)
                .ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Products()
        {
            var products = await _context.Products
                .Include(p => p.Reviews.Where(r => r.Status == ApprovalStatus.Approved))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Reviews.Where(r => r.Status == ApprovalStatus.Approved))
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return RedirectToAction(nameof(Index));

            var products = await _context.Products
                .Include(p => p.Reviews.Where(r => r.Status == ApprovalStatus.Approved))
                .Where(p => p.Name.Contains(q) || p.Brand.Contains(q) || p.Description.Contains(q))
                .ToListAsync();
            
            ViewBag.SearchTerm = q;
            return View("Products", products);
        }

        public async Task<IActionResult> Category(int id)
        {
            var allCategories = await _context.Categories.ToListAsync();
            
            var targetCategory = allCategories.FirstOrDefault(c => c.Id == id);
            if (targetCategory == null) return NotFound();

            var categoryIds = new List<int> { id };
            void AddSubCategories(int parentId)
            {
                var children = allCategories.Where(c => c.ParentId == parentId).ToList();
                foreach (var child in children)
                {
                    categoryIds.Add(child.Id);
                    AddSubCategories(child.Id);
                }
            }
            AddSubCategories(id);

            var products = await _context.Products
                .Include(p => p.Reviews.Where(r => r.Status == ApprovalStatus.Approved))
                .Where(p => categoryIds.Contains(p.CategoryId))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            ViewBag.CategoryName = targetCategory.Name;
            
            return View("Products", products);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
