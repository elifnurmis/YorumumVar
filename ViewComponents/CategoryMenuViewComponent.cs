using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosmeticReviewApp.Data;

namespace CosmeticReviewApp.ViewComponents
{
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public CategoryMenuViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try 
            {
                if (!_context.Database.CanConnect()) return View(new List<CosmeticReviewApp.Models.Category>());
                
                var categories = await _context.Categories
                    .Where(c => c.ShowInMenu && c.ParentId == null)
                    .Include(c => c.SubCategories)
                    .ToListAsync();
                return View(categories);
            }
            catch
            {
                 return View(new List<CosmeticReviewApp.Models.Category>());
            }
        }
    }
}
