using ComicSystem.Models;
using ComicSystem.Services;
using ComicSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ComicSystem.Controllers
{
    public class ComicBooksController : Controller
    {
        private readonly IComicBookService _comicBookService;

        public ComicBooksController(IComicBookService comicBookService)
        {
            _comicBookService = comicBookService;
        }

        // GET: ComicBooks
        public async Task<IActionResult> Index()
        {
            var comicBooks = await _comicBookService.GetAllAsync();
            var viewModel = new List<ComicBookViewModel>();

            foreach (var book in comicBooks)
            {
                viewModel.Add(new ComicBookViewModel
                {
                    Id = book.Id,
                    ComicBookId = book.ComicBookId,
                    Title = book.Title,
                    Author = book.Author,
                    PricePerDay = book.PricePerDay,
                    IsAvailable = book.IsAvailable
                });
            }

            return View(viewModel);
        }

        // GET: ComicBooks/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comicBook = await _comicBookService.GetByIdAsync(id);
            if (comicBook == null)
            {
                return NotFound();
            }

            var viewModel = new ComicBookViewModel
            {
                Id = comicBook.Id,
                ComicBookId = comicBook.ComicBookId,
                Title = comicBook.Title,
                Author = comicBook.Author,
                PricePerDay = comicBook.PricePerDay,
                IsAvailable = comicBook.IsAvailable
            };

            return View(viewModel);
        }

        // GET: ComicBooks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ComicBooks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ComicBookViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var comicBook = new ComicBook
                {
                    Title = viewModel.Title,
                    Author = viewModel.Author,
                    PricePerDay = viewModel.PricePerDay,
                    IsAvailable = viewModel.IsAvailable
                };

                await _comicBookService.CreateAsync(comicBook);
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        // GET: ComicBooks/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comicBook = await _comicBookService.GetByIdAsync(id);
            if (comicBook == null)
            {
                return NotFound();
            }

            var viewModel = new ComicBookViewModel
            {
                Id = comicBook.Id,
                ComicBookId = comicBook.ComicBookId,
                Title = comicBook.Title,
                Author = comicBook.Author,
                PricePerDay = comicBook.PricePerDay,
                IsAvailable = comicBook.IsAvailable
            };

            return View(viewModel);
        }

        // POST: ComicBooks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, ComicBookViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var comicBook = await _comicBookService.GetByIdAsync(id);
                if (comicBook == null)
                {
                    return NotFound();
                }

                comicBook.Title = viewModel.Title;
                comicBook.Author = viewModel.Author;
                comicBook.PricePerDay = viewModel.PricePerDay;
                comicBook.IsAvailable = viewModel.IsAvailable;

                await _comicBookService.UpdateAsync(id, comicBook);
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        // GET: ComicBooks/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comicBook = await _comicBookService.GetByIdAsync(id);
            if (comicBook == null)
            {
                return NotFound();
            }

            var viewModel = new ComicBookViewModel
            {
                Id = comicBook.Id,
                ComicBookId = comicBook.ComicBookId,
                Title = comicBook.Title,
                Author = comicBook.Author,
                PricePerDay = comicBook.PricePerDay,
                IsAvailable = comicBook.IsAvailable
            };

            return View(viewModel);
        }

        // POST: ComicBooks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _comicBookService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}