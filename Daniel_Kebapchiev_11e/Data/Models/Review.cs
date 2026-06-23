using System.ComponentModel.DataAnnotations;

namespace Daniel_Kebapchiev_11e.Data.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Авторът е задължителен.")]
        [StringLength(100)]
        [Display(Name = "Автор")]
        public string AuthorName { get; set; } = null!;

        [Required(ErrorMessage = "Оценката е задължителна.")]
        [Range(1, 5, ErrorMessage = "Оценката трябва да е между 1 и 5.")]
        [Display(Name = "Оценка")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Коментарът е задължителен.")]
        [StringLength(1000)]
        [Display(Name = "Коментар")]
        public string Comment { get; set; } = null!;

        [Required(ErrorMessage = "Датата на посещение е задължителна.")]
        [Display(Name = "Дата на посещение")]
        public DateTime VisitDate { get; set; }

        [Required(ErrorMessage = "Полето е задължително.")]
        [Display(Name = "Препоръчвате ли?")]
        public bool IsRecommended { get; set; }

        [Required(ErrorMessage = "Забележителността е задължителна.")]
        [Display(Name = "Забележителност")]
        public int AttractionId { get; set; }
        public Attraction Attraction { get; set; } = null!;
    }
}
