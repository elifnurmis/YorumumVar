using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CosmeticReviewApp.Models
{
    public class Tag
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Etiket adı gereklidir.")]
        [StringLength(50)]
        [Display(Name = "Etiket Adı")]
        public string Name { get; set; }

        public ICollection<ProductTag> ProductTags { get; set; }
    }
}
