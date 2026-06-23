using System.ComponentModel.DataAnnotations;

namespace Daniel_Kebapchiev_11e.Data.Models
{
    public class Photo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "URL на снимката е задължителен.")]
        [StringLength(500)]
        [Display(Name = "URL на снимката")]
        public string ImageUrl { get; set; } = null!;

        [Required(ErrorMessage = "Надписът е задължителен.")]
        [StringLength(200)]
        [Display(Name = "Надпис")]
        public string Caption { get; set; } = null!;

        [Required(ErrorMessage = "Датата е задължителна.")]
        [Display(Name = "Дата на качване")]
        public DateTime UploadDate { get; set; }

        [Required(ErrorMessage = "Полето е задължително.")]
        [Display(Name = "Корица?")]
        public bool IsCoverPhoto { get; set; }

        [Required(ErrorMessage = "Авторът е задължителен.")]
        [StringLength(100)]
        [Display(Name = "Фотограф")]
        public string Photographer { get; set; } = null!;

        [Required(ErrorMessage = "Забележителността е задължителна.")]
        [Display(Name = "Забележителност")]
        public int AttractionId { get; set; }
        public Attraction Attraction { get; set; } = null!;
    }
}
