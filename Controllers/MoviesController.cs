using Microsoft.AspNetCore.Mvc;
using MovieWebApp.Models;
using MovieWebApp.Services;
namespace MovieWebApp.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieService _service;

        public MoviesController(MovieService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var movies = await _service.GetAllAsync();
            return View(movies);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (!ModelState.IsValid) return View(movie);

            var success = await _service.AddAsync(movie);
            if (!success) return View(movie);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

