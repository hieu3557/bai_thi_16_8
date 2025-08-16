using ComicSystem.Models;
using ComicSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ComicSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IComicBookService _comicBookService;
        private readonly IRentalService _rentalService;

        public HomeController(
            ILogger<HomeController> logger,
            IComicBookService comicBookService,
            IRentalService rentalService)
        {
            _logger = logger;
            _comicBookService = comicBookService;
            _rentalService = rentalService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ComicBookCount = (await _comicBookService.GetAllAsync()).Count;
            ViewBag.RentalCount = (await _rentalService.GetAllAsync()).Count;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}