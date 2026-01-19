using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosmeticReviewApp.Data;
using CosmeticReviewApp.Models;
using System.Security.Claims;

namespace CosmeticReviewApp.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public UserController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> MyReviews()
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            var reviews = await _context.Reviews
                .Include(r => r.Product)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(reviews);
        }

        [HttpGet]
        public async Task<IActionResult> AddReview(int productId)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == userId);

            var model = new AddReviewViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name
            };

            if (existingReview != null)
            {
                model.Rating = existingReview.Rating;
                model.Comment = existingReview.Comment;
                model.PricePaid = existingReview.PricePaid;
                model.ExistingImageUrl = existingReview.ImageUrl;
                model.IsEdit = true;
                
                if(existingReview.Status == ApprovalStatus.Pending)
                    TempData["InfoMessage"] = "Zaten bekleyen bir değerlendirmeniz var. Güncellemek onu kuyrukta tutacaktır.";
                else if(existingReview.Status == ApprovalStatus.Approved)
                    TempData["InfoMessage"] = "Onaylanmış değerlendirmenizi güncelliyorsunuz. Tekrar moderasyona gönderilecektir.";
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(AddReviewViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirst("UserId").Value);
                
                var review = await _context.Reviews
                    .FirstOrDefaultAsync(r => r.ProductId == model.ProductId && r.UserId == userId);
                
                bool isUpdate = review != null;

                if (!isUpdate)
                {
                    review = new Review
                    {
                        ProductId = model.ProductId,
                        UserId = userId,
                        CreatedAt = DateTime.Now
                    };
                }

                string imageUrl = review.ImageUrl;
                if (model.Image != null)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                    
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.Image.FileName;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.Image.CopyToAsync(fileStream);
                    }
                    imageUrl = "/uploads/" + uniqueFileName;
                }

                review.Rating = model.Rating;
                review.Comment = model.Comment;
                review.PricePaid = model.PricePaid;
                review.ImageUrl = imageUrl;
                review.Status = ApprovalStatus.Pending;
                review.CreatedAt = DateTime.Now;

                if (isUpdate)
                {
                    _context.Reviews.Update(review);
                    TempData["SuccessMessage"] = "Değerlendirmeniz güncellendi ve onaya gönderildi!";
                }
                else
                {
                    _context.Reviews.Add(review);
                    TempData["SuccessMessage"] = "Değerlendirmeniz onaya gönderildi!";
                }
                
                await _context.SaveChangesAsync();
                return RedirectToAction("MyReviews");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult SuggestProduct()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SuggestProduct(ProductSuggestion suggestion)
        {
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirst("UserId").Value);
                suggestion.UserId = userId;
                suggestion.Status = ApprovalStatus.Pending;
                suggestion.CreatedAt = DateTime.Now;

                _context.ProductSuggestions.Add(suggestion);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Ürün önerisi başarıyla gönderildi!";
                return RedirectToAction("MyReviews");
            }
            return View(suggestion);
        }
    }
}
