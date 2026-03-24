using StreamFlix.Data;
using StreamFlix.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;


namespace StreamFlix.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string category, string sortBy, string searchTerm)
{
    var filteredMovies = _context.Movies.ToList();

    if (!string.IsNullOrEmpty(category))
    {
        filteredMovies = filteredMovies
            .Where(m => m.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    if (!string.IsNullOrEmpty(searchTerm))
    {
        filteredMovies = filteredMovies
            .Where(m => m.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    if (sortBy == "rating")
    {
        filteredMovies = filteredMovies
            .OrderByDescending(m => m.Rating)
            .ToList();
    }

    var username = HttpContext.Session.GetString("user");
    if (username != null)
    {
        var user = _context.Users.FirstOrDefault(u => u.Name == username);
        if (user != null)
        {
            var watchlistIds = _context.Watchlists
                .Where(w => w.UserId == user.Id)
                .Select(w => w.MovieId)
                .ToList();
            ViewBag.WatchlistIds = watchlistIds;
        }
    }

    // ✅ SLIDER İÇİN ÖNE ÇIKAN FİLMLERİ GÖNDERİYORUZ
    var sliderMovies = _context.Movies.Take(5).ToList();
    ViewBag.SliderMovies = sliderMovies;

    return View(filteredMovies);
}

        public IActionResult Details(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
                return NotFound();

            var comments = _context.Comments
                .Where(c => c.MovieId == id)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            ViewBag.Comments = comments;

            return View(movie);
        }

        [HttpPost]
        public IActionResult AddComment(int movieId, string username, string text)
        {
            var comment = new Comment
            {
                MovieId = movieId,
                Username = username,
                Text = text,
                CreatedAt = DateTime.Now
            };

            _context.Comments.Add(comment);
            _context.SaveChanges();

            TempData["Message"] = "Yorum kaydedildi!";
            return RedirectToAction("Details", new { id = movieId });
        }

        [HttpPost]
        public IActionResult RateMovie(int movieId, int score)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.Id == movieId);
            if (movie != null && score >= 1 && score <= 5)
            {
                movie.RatingCount++;
                movie.Rating = ((movie.Rating * (movie.RatingCount - 1)) + score) / movie.RatingCount;
                _context.SaveChanges();
            }
            return RedirectToAction("Details", new { id = movieId });
        }

        [HttpPost]
        public IActionResult ToggleFavorite(int movieId)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.Id == movieId);
            if (movie != null)
            {
                movie.IsFavorite = !movie.IsFavorite;
                _context.SaveChanges();
            }
            return RedirectToAction("Details", new { id = movieId });
        }

        public IActionResult Favorites()
        {
            var favoriteMovies = _context.Movies.Where(m => m.IsFavorite).ToList();
            return View("Index", favoriteMovies);
        }

        [HttpPost]
        public IActionResult ToggleWatchlist(int movieId)
        {
            var username = HttpContext.Session.GetString("user");
            if (username == null)
                return RedirectToAction("Login", "Auth");

            var user = _context.Users.FirstOrDefault(u => u.Name == username);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var existing = _context.Watchlists.FirstOrDefault(w => w.UserId == user.Id && w.MovieId == movieId);

            if (existing != null)
            {
                _context.Watchlists.Remove(existing);
            }
            else
            {
                _context.Watchlists.Add(new UserWatchlist { UserId = user.Id, MovieId = movieId });
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult MyWatchlist()
        {
            var username = HttpContext.Session.GetString("user");
            if (username == null)
                return RedirectToAction("Login", "Auth");

            var user = _context.Users.FirstOrDefault(u => u.Name == username);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var movieIds = _context.Watchlists
                .Where(w => w.UserId == user.Id)
                .Select(w => w.MovieId)
                .ToList();

            var watchlistMovies = _context.Movies
                .Where(m => movieIds.Contains(m.Id))
                .ToList();

            return View("Index", watchlistMovies);
        }
    }
}
