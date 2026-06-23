using System.ComponentModel.DataAnnotations;

namespace Daniel_Kebapchiev_11e.Data.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на категорията е задължително.")]
        [StringLength(100)]
        [Display(Name = "Категория")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Описанието е задължително.")]
        [StringLength(500)]
        [Display(Name = "Описание")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Иконата е задължителна.")]
        [StringLength(100)]
        [Display(Name = "Bootstrap икона")]
        public string IconClass { get; set; } = null!;

        [Required(ErrorMessage = "Цветът е задължителен.")]
        [StringLength(20)]
        [Display(Name = "Цвят (hex)")]
        public string ColorCode { get; set; } = null!;

        [Required(ErrorMessage = "Полето е задължително.")]
        [Display(Name = "Природна забележителност?")]
        public bool IsNatural { get; set; }

        // Navigation
        public List<Attraction> Attractions { get; set; } = new();
    }
}
