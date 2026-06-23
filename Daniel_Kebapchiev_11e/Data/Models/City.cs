using System.ComponentModel.DataAnnotations;

namespace Daniel_Kebapchiev_11e.Data.Models
{
    public class City
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на града е задължително.")]
        [StringLength(100, ErrorMessage = "Името не може да надвишава 100 символа.")]
        [Display(Name = "Град")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Регионът е задължителен.")]
        [StringLength(100)]
        [Display(Name = "Регион")]
        public string Region { get; set; } = null!;

        [Required(ErrorMessage = "Описанието е задължително.")]
        [StringLength(1000)]
        [Display(Name = "Описание")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Населението е задължително.")]
        [Range(1, 10_000_000, ErrorMessage = "Невалидно население.")]
        [Display(Name = "Население")]
        public int Population { get; set; }

        [Required(ErrorMessage = "URL на снимката е задължителен.")]
        [StringLength(500)]
        [Display(Name = "Снимка (URL)")]
        public string ImageUrl { get; set; } = null!;

        // Navigation
        public List<Attraction> Attractions { get; set; } = new();
    }
}
