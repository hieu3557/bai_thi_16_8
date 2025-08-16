using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComicSystem.ViewModels
{
    public class AddToRentalViewModel
    {
        [Required]
        [Display(Name = "Comic Book")]
        public string ComicBookId { get; set; }

        [Required]
        [Display(Name = "Quantity")]
        [Range(1, 10)]
        public int Quantity { get; set; } = 1;

        public List<ComicBookViewModel> AvailableBooks { get; set; } = new List<ComicBookViewModel>();
    }
}