using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CosmeticReviewApp.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı gereklidir.")]
        [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; }

        [Display(Name = "Menüde Göster")]
        public bool ShowInMenu { get; set; }

        public int? ParentId { get; set; }
        
        [ForeignKey("ParentId")]
        public Category? Parent { get; set; }
        
        public ICollection<Category>? SubCategories { get; set; }
        public ICollection<ProductCategory>? ProductCategories { get; set; }
    }
}
