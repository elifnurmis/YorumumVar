using System;
using System.ComponentModel.DataAnnotations;

namespace CosmeticReviewApp.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Puan gereklidir.")]
        [Display(Name = "Puan")]
        public int Rating { get; set; } // 1-5

        [Required(ErrorMessage = "Yorum gereklidir.")]
        [Display(Name = "Yorum")]
        public string Comment { get; set; }

        public decimal? PricePaid { get; set; }

        public string? ImageUrl { get; set; }

        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

        [Display(Name = "Bekleyen Ekleme")]
        public string? PendingAddition { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign Keys
        public int UserId { get; set; }
        public User User { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
