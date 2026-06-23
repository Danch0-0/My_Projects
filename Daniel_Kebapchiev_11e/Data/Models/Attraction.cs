using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Daniel_Kebapchiev_11e.Data.Models
{
    public class Attraction
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името е задължително.")]
        [StringLength(200)]
        [Display(Name = "Забележителност")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Описанието е задължително.")]
        [StringLength(2000)]
        [Display(Name = "Описание")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Годината е задължителна.")]
        [Range(1, 2100, ErrorMessage = "Невалидна година.")]
        [Display(Name = "Година на построяване")]
        public int YearBuilt { get; set; }

        [Required(ErrorMessage = "Цената е задължителна.")]
        [Range(0, 10000)]
        [Display(Name = "Вход (лв.)")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal EntryFee { get; set; }

        [Required(ErrorMessage = "URL на снимката е задължителен.")]
        [StringLength(500)]
        [Display(Name = "Снимка (URL)")]
        public string ImageUrl { get; set; } = null!;

        [Required(ErrorMessage = "Адресът е задължителен.")]
        [StringLength(300)]
        [Display(Name = "Адрес")]
        public string Address { get; set; } = null!;

        [Required(ErrorMessage = "Градът е задължителен.")]
        [Display(Name = "Град")]
        public int CityId { get; set; }
        public City City { get; set; } = null!;

        [Required(ErrorMessage = "Категорията е задължителна.")]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        // Navigation
        public List<Review> Reviews { get; set; } = new();
        public List<Photo> Photos { get; set; } = new();
    }
}
