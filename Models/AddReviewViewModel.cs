using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CosmeticReviewApp.Models
{
    public class AddReviewViewModel
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }

        [Required(ErrorMessage = "Puan gereklidir.")]
        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
        [Display(Name = "Puan")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Yorum gereklidir.")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Yorum en az {2}, en fazla {1} karakter olmalıdır.")]
        [Display(Name = "Yorum")]
        public string Comment { get; set; }

        [Display(Name = "Ödenen Fiyat")]
        [DataType(DataType.Currency)]
        public decimal? PricePaid { get; set; }

        [Display(Name = "Ürün Fotoğrafı")]
        public IFormFile? Image { get; set; }

        public string? ExistingImageUrl { get; set; }
        public bool IsEdit { get; set; }
    }
}
