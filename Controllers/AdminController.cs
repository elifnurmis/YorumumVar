using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosmeticReviewApp.Data;
using CosmeticReviewApp.Models;

namespace CosmeticReviewApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.PendingReviewsCount = await _context.Reviews.CountAsync(r => r.Status == ApprovalStatus.Pending);
            ViewBag.PendingSuggestionsCount = await _context.ProductSuggestions.CountAsync(s => s.Status == ApprovalStatus.Pending);
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            
            return View();
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.OrderByDescending(u => u.Id).ToListAsync();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(User user)
        {
            ModelState.Remove("Password");
            ModelState.Remove("Reviews");
            ModelState.Remove("ProductSuggestions");

            if (ModelState.IsValid)
            {
                var dbUser = await _context.Users.FindAsync(user.Id);
                if (dbUser == null) return NotFound();

                dbUser.FullName = user.FullName;
                dbUser.Email = user.Email;
                dbUser.Role = user.Role;
                
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Kullanıcı başarıyla güncellendi.";
                return RedirectToAction(nameof(Users));
            }
            return View(user);
        }
        
        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var currentUserId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            if(id == currentUserId) 
            {
                TempData["ErrorMessage"] = "Kendi yönetici hesabınızı silemezsiniz!";
                return RedirectToAction(nameof(Users));
            }

            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Kullanıcı başarıyla silindi.";
            }
            return RedirectToAction(nameof(Users));
        }

        public async Task<IActionResult> Products()
        {
            return View(await _context.Products.OrderByDescending(p => p.CreatedAt).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct(int? suggestionId)
        {
            var product = new Product();
            if (suggestionId.HasValue)
            {
                var suggestion = await _context.ProductSuggestions.FindAsync(suggestionId.Value);
                if (suggestion != null)
                {
                    product.Name = suggestion.ProductName;
                    product.Brand = suggestion.Brand;
                    product.Description = suggestion.Description;
                    ViewBag.SuggestionId = suggestionId;
                    TempData["InfoMessage"] = "Onayı tamamlamak için lütfen bir Resim URL'si ekleyin.";
                }
            }
            
            ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(Product product, int? suggestionId)
        {
            ModelState.Remove("Reviews");
            ModelState.Remove("Category");
            ModelState.Remove("ProductCategories");
            ModelState.Remove("ProductTags");

            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try 
                {
                    product.CreatedAt = DateTime.Now;
                    _context.Products.Add(product);
                    await _context.SaveChangesAsync();

                    if (suggestionId.HasValue)
                    {
                        var suggestion = await _context.ProductSuggestions.FindAsync(suggestionId.Value);
                        if(suggestion != null)
                        {
                            suggestion.Status = ApprovalStatus.Approved;
                            _context.ProductSuggestions.Update(suggestion);
                            await _context.SaveChangesAsync();
                        }
                    }

                    await transaction.CommitAsync();
                    TempData["SuccessMessage"] = "Ürün başarıyla oluşturuldu!";
                    return RedirectToAction(nameof(Products));
                }
                catch(Exception ex)
                {
                     await transaction.RollbackAsync();
                     ModelState.AddModelError("", "Ürün kaydedilirken hata oluştu: " + ex.Message);
                }
            }
            ViewBag.SuggestionId = suggestionId;
            ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }
        
        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(Product product)
        {
            ModelState.Remove("Reviews");
            ModelState.Remove("Category");
            ModelState.Remove("ProductCategories");
            ModelState.Remove("ProductTags");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Ürün güncellendi!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Products.AnyAsync(e => e.Id == product.Id))
                        return NotFound();
                    else 
                        throw;
                }
                return RedirectToAction(nameof(Products));
            }
            ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                if(await _context.Reviews.AnyAsync(r => r.ProductId == id))
                {
                     TempData["ErrorMessage"] = "Mevcut değerlendirmeleri olan ürün silinemez.";
                     return RedirectToAction(nameof(Products));
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Ürün silindi.";
            }
            return RedirectToAction(nameof(Products));
        }

        public async Task<IActionResult> Reviews()
        {
            var reviews = await _context.Reviews
                .Include(r => r.Product)
                .Include(r => r.User)
                .Where(r => r.Status == ApprovalStatus.Pending)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();
            return View(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                review.Status = ApprovalStatus.Approved;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Değerlendirme onaylandı.";
            }
            return RedirectToAction(nameof(Reviews));
        }

        [HttpPost]
        public async Task<IActionResult> RejectReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                review.Status = ApprovalStatus.Rejected;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Değerlendirme reddedildi.";
            }
            return RedirectToAction(nameof(Reviews));
        }

        public async Task<IActionResult> Suggestions()
        {
            var suggestions = await _context.ProductSuggestions
                .Include(ps => ps.User)
                .Where(ps => ps.Status == ApprovalStatus.Pending)
                .OrderByDescending(ps => ps.CreatedAt)
                .ToListAsync();
            return View(suggestions);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveSuggestion(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try 
            {
                var suggestion = await _context.ProductSuggestions.FindAsync(id);
                if (suggestion != null)
                {
                    var newProduct = new Product
                    {
                        Name = suggestion.ProductName,
                        Brand = suggestion.Brand,
                        Description = suggestion.Description,
                        CreatedAt = DateTime.Now
                    };
                    _context.Products.Add(newProduct);
                    await _context.SaveChangesAsync();

                    suggestion.Status = ApprovalStatus.Approved;
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();
                    TempData["SuccessMessage"] = "Öneri onaylandı ve ürün oluşturuldu.";
                }
            }
            catch(Exception)
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = "Öneri onaylanırken hata oluştu.";
            }
            return RedirectToAction(nameof(Suggestions));
        }

        [HttpPost]
        public async Task<IActionResult> RejectSuggestion(int id)
        {
            var suggestion = await _context.ProductSuggestions.FindAsync(id);
            if (suggestion != null)
            {
                suggestion.Status = ApprovalStatus.Rejected;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Öneri reddedildi.";
            }
            return RedirectToAction(nameof(Suggestions));
        }

        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories.Include(c => c.Parent).ToListAsync();
            return View(categories);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            ViewBag.ParentId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            ModelState.Remove("Parent");
            ModelState.Remove("SubCategories");
            ModelState.Remove("ProductCategories");

            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Kategori eklendi.";
                return RedirectToAction(nameof(Categories));
            }
            ViewBag.ParentId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "Id", "Name", category.ParentId);
            return View(category);
        }

        [HttpGet]
        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            
            ViewBag.ParentId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                _context.Categories.Where(c => c.Id != id), "Id", "Name", category.ParentId);
                
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(Category category)
        {
            ModelState.Remove("Parent");
            ModelState.Remove("SubCategories");
            ModelState.Remove("ProductCategories");
            
            if (ModelState.IsValid)
            {
                if (category.ParentId == category.Id)
                {
                    ModelState.AddModelError("ParentId", "Kategori kendi kendisinin ebeveyni olamaz.");
                }
                else 
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Kategori güncellendi.";
                    return RedirectToAction(nameof(Categories));
                }
            }
            
            ViewBag.ParentId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                _context.Categories.Where(c => c.Id != category.Id), "Id", "Name", category.ParentId);
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
             var category = await _context.Categories.FindAsync(id);
             if(category != null)
             {
                 _context.Categories.Remove(category);
                 await _context.SaveChangesAsync();
                 TempData["SuccessMessage"] = "Kategori silindi.";
             }
             return RedirectToAction(nameof(Categories));
        }

    }
}
