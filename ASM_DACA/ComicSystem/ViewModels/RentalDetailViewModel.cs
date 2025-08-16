using System.ComponentModel.DataAnnotations;

namespace ComicSystem.ViewModels
{
    public class RentalDetailViewModel
    {
        public string Id { get; set; }

        [Display(Name = "Rental Detail ID")]
        public int RentalDetailId { get; set; }

        public string RentalId { get; set; }

        [Required]
        [Display(Name = "Comic Book")]
        public string ComicBookId { get; set; }

        [Display(Name = "Book Title")]
        public string BookTitle { get; set; }

        [Required]
        [Display(Name = "Quantity")]
        [Range(1, 10)]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Price Per Day")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal PricePerDay { get; set; }
    }
}
