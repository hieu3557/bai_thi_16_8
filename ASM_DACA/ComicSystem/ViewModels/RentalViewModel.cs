using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComicSystem.ViewModels
{
    public class RentalViewModel
    {
        public string Id { get; set; }

        [Display(Name = "Rental ID")]
        public int RentalId { get; set; }

        [Required]
        [Display(Name = "Customer")]
        public string CustomerId { get; set; }

        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; }

        [Required]
        [Display(Name = "Rental Date")]
        [DataType(DataType.Date)]
        public DateTime RentalDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Return Date")]
        [DataType(DataType.Date)]
        public DateTime ReturnDate { get; set; } = DateTime.Now.AddDays(7);

        [Display(Name = "Status")]
        public string Status { get; set; } = "Pending";

        public List<RentalDetailViewModel> RentalDetails { get; set; } = new List<RentalDetailViewModel>();
    }
}
