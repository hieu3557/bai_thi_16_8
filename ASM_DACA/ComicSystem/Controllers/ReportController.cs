using ComicSystem.Models;
using ComicSystem.Services;
using ComicSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ComicSystem.Controllers
{
    public class ReportController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly ICustomerService _customerService;
        private readonly IComicBookService _comicBookService;

        public ReportController(
            IRentalService rentalService,
            ICustomerService customerService,
            IComicBookService comicBookService)
        {
            _rentalService = rentalService;
            _customerService = customerService;
            _comicBookService = comicBookService;
        }

        // GET: Report
        public IActionResult Index()
        {
            var viewModel = new RentalReportViewModel();
            return View(viewModel);
        }

        // POST: Report
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(RentalReportViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var rentals = await _rentalService.GetRentalsBetweenDatesAsync(viewModel.StartDate, viewModel.EndDate);

                int itemNo = 1;
                foreach (var rental in rentals)
                {
                    var customer = await _customerService.GetByIdAsync(rental.CustomerId);

                    foreach (var detail in rental.RentalDetails)
                    {
                        var comicBook = await _comicBookService.GetByIdAsync(detail.ComicBookId);

                        viewModel.ReportItems.Add(new RentalReportItemViewModel
                        {
                            No = itemNo++,
                            BookName = comicBook?.Title,
                            RentalDate = rental.RentalDate,
                            ReturnDate = rental.ReturnDate,
                            CustomerName = customer?.FullName,
                            Quantity = detail.Quantity
                        });
                    }
                }
            }

            return View(viewModel);
        }
    }
}
