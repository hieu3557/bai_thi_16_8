using System.ComponentModel.DataAnnotations;

namespace ComicSystem.ViewModels
{
    public class ComicBookViewModel
    {
        public string Id { get; set; }

        [Display(Name = "Comic Book ID")]
        public int ComicBookId { get; set; }

        [Required]
        [Display(Name = "Title")]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Author")]
        public string Author { get; set; }

        [Required]
        [Display(Name = "Price Per Day")]
        [Range(0.01, 1000.00)]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal PricePerDay { get; set; }

        [Display(Name = "Available")]
        public bool IsAvailable { get; set; } = true;
    }
}