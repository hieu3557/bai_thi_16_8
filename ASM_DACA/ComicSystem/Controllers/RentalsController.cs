using ComicSystem.Models;
using ComicSystem.Services;
using ComicSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ComicSystem.Controllers
{
    public class RentalsController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly ICustomerService _customerService;
        private readonly IComicBookService _comicBookService;

        public RentalsController(
            IRentalService rentalService,
            ICustomerService customerService,
            IComicBookService comicBookService)
        {
            _rentalService = rentalService;
            _customerService = customerService;
            _comicBookService = comicBookService;
        }

        // GET: Rentals
        public async Task<IActionResult> Index()
        {
            var rentals = await _rentalService.GetAllAsync();
            var viewModel = new List<RentalViewModel>();

            foreach (var rental in rentals)
            {
                var customer = await _customerService.GetByIdAsync(rental.CustomerId);

                var rentalViewModel = new RentalViewModel
                {
                    Id = rental.Id,
                    RentalId = rental.RentalId,
                    CustomerId = rental.CustomerId,
                    CustomerName = customer?.FullName,
                    RentalDate = rental.RentalDate,
                    ReturnDate = rental.ReturnDate,
                    Status = rental.Status,
                    RentalDetails = new List<RentalDetailViewModel>()
                };

                foreach (var detail in rental.RentalDetails)
                {
                    var comicBook = await _comicBookService.GetByIdAsync(detail.ComicBookId);

                    rentalViewModel.RentalDetails.Add(new RentalDetailViewModel
                    {
                        Id = detail.Id,
                        RentalDetailId = detail.RentalDetailId,
                        RentalId = detail.RentalId,
                        ComicBookId = detail.ComicBookId,
                        BookTitle = comicBook?.Title,
                        Quantity = detail.Quantity,
                        PricePerDay = detail.PricePerDay
                    });
                }

                viewModel.Add(rentalViewModel);
            }

            return View(viewModel);
        }

        // GET: Rentals/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _rentalService.GetByIdAsync(id);
            if (rental == null)
            {
                return NotFound();
            }

            var customer = await _customerService.GetByIdAsync(rental.CustomerId);

            var viewModel = new RentalViewModel
            {
                Id = rental.Id,
                RentalId = rental.RentalId,
                CustomerId = rental.CustomerId,
                CustomerName = customer?.FullName,
                RentalDate = rental.RentalDate,
                ReturnDate = rental.ReturnDate,
                Status = rental.Status,
                RentalDetails = new List<RentalDetailViewModel>()
            };

            foreach (var detail in rental.RentalDetails)
            {
                var comicBook = await _comicBookService.GetByIdAsync(detail.ComicBookId);

                viewModel.RentalDetails.Add(new RentalDetailViewModel
                {
                    Id = detail.Id,
                    RentalDetailId = detail.RentalDetailId,
                    RentalId = detail.RentalId,
                    ComicBookId = detail.ComicBookId,
                    BookTitle = comicBook?.Title,
                    Quantity = detail.Quantity,
                    PricePerDay = detail.PricePerDay
                });
            }

            return View(viewModel);
        }

        // GET: Rentals/Create
        public async Task<IActionResult> Create()
        {
            var customers = await _customerService.GetAllAsync();
            ViewBag.Customers = new SelectList(customers, "Id", "FullName");

            var viewModel = new RentalViewModel
            {
                RentalDate = DateTime.Now,
                ReturnDate = DateTime.Now.AddDays(7)
            };

            return View(viewModel);
        }

        // POST: Rentals/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RentalViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var rental = new Rental
                {
                    CustomerId = viewModel.CustomerId,
                    RentalDate = viewModel.RentalDate,
                    ReturnDate = viewModel.ReturnDate,
                    Status = "Pending",
                    RentalDetails = new List<RentalDetail>()
                };

                await _rentalService.CreateAsync(rental);

                // Redirect to add items to the rental
                return RedirectToAction(nameof(AddItems), new { id = rental.Id });
            }

            // If we got this far, something failed, redisplay form
            var customers = await _customerService.GetAllAsync();
            ViewBag.Customers = new SelectList(customers, "Id", "FullName", viewModel.CustomerId);

            return View(viewModel);
        }

        // GET: Rentals/AddItems/5
        public async Task<IActionResult> AddItems(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _rentalService.GetByIdAsync(id);
            if (rental == null)
            {
                return NotFound();
            }

            var customer = await _customerService.GetByIdAsync(rental.CustomerId);
            var availableBooks = await _comicBookService.GetAllAsync();

            var viewModel = new AddToRentalViewModel
            {
                AvailableBooks = availableBooks
                    .Where(b => b.IsAvailable)
                    .Select(b => new ComicBookViewModel
                    {
                        Id = b.Id,
                        ComicBookId = b.ComicBookId,
                        Title = b.Title,
                        Author = b.Author,
                        PricePerDay = b.PricePerDay
                    }).ToList()
            };

            ViewBag.RentalId = id;
            ViewBag.CustomerName = customer?.FullName;
            ViewBag.RentalDate = rental.RentalDate.ToShortDateString();
            ViewBag.ReturnDate = rental.ReturnDate.ToShortDateString();

            ViewBag.ComicBooks = new SelectList(viewModel.AvailableBooks, "Id", "Title");

            return View(viewModel);
        }

        // POST: Rentals/AddItems/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItems(string id, AddToRentalViewModel viewModel)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _rentalService.GetByIdAsync(id);
            if (rental == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var comicBook = await _comicBookService.GetByIdAsync(viewModel.ComicBookId);
                if (comicBook == null || !comicBook.IsAvailable)
                {
                    ModelState.AddModelError("ComicBookId", "Selected comic book is not available.");
                    return await ReloadAddItemsView(id, viewModel);
                }

                // Create new rental detail
                var rentalDetail = new RentalDetail
                {
                    RentalId = id,
                    ComicBookId = viewModel.ComicBookId,
                    Quantity = viewModel.Quantity,
                    PricePerDay = comicBook.PricePerDay
                };

                // Add to rental
                rental.RentalDetails.Add(rentalDetail);
                await _rentalService.UpdateAsync(id, rental);

                // Update comic book availability
                comicBook.IsAvailable = false;
                await _comicBookService.UpdateAsync(comicBook.Id, comicBook);

                return RedirectToAction(nameof(Details), new { id });
            }

            return await ReloadAddItemsView(id, viewModel);
        }

        private async Task<IActionResult> ReloadAddItemsView(string rentalId, AddToRentalViewModel viewModel)
        {
            var rental = await _rentalService.GetByIdAsync(rentalId);
            var customer = await _customerService.GetByIdAsync(rental.CustomerId);
            var availableBooks = await _comicBookService.GetAllAsync();

            viewModel.AvailableBooks = availableBooks
                .Where(b => b.IsAvailable)
                .Select(b => new ComicBookViewModel
                {
                    Id = b.Id,
                    ComicBookId = b.ComicBookId,
                    Title = b.Title,
                    Author = b.Author,
                    PricePerDay = b.PricePerDay
                }).ToList();

            ViewBag.RentalId = rentalId;
            ViewBag.CustomerName = customer?.FullName;
            ViewBag.RentalDate = rental.RentalDate.ToShortDateString();
            ViewBag.ReturnDate = rental.ReturnDate.ToShortDateString();

            ViewBag.ComicBooks = new SelectList(viewModel.AvailableBooks, "Id", "Title", viewModel.ComicBookId);

            return View(viewModel);
        }
    }
}