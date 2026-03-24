using StreamFlix.Data; // AppDbContext
using StreamFlix.Models; // Movie, User, UserFavorite
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace StreamFlix.Controllers
{
    public class MovieController : Controller
    {
        private readonly AppDbContext _context;

        public MovieController(AppDbContext context)
        {
            _context = context;
        }

        // ---- Listelemeler ----
        public IActionResult Movies()
        {
            var movies = _context.Movies.Where(m => m.Type == "Film").ToList();
            return View(movies);
        }

        public IActionResult Series()
        {
            var series = _context.Movies.Where(m => m.Type == "Dizi").ToList();
            return View(series);
        }

        public IActionResult SeriesList()
        {
            var series = _context.Movies.Where(m => m.Type == "Dizi").ToList();
            return View(series); // Views/Movie/SeriesList.cshtml
        }

        public IActionResult MoviesList()
        {
            var movies = _context.Movies.Where(m => m.Type == "Film").ToList();
            return View(movies); // Views/Movie/MoviesList.cshtml
        }

        // ---- Detay ----
        public IActionResult Details(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();

            var related = _context.Movies
                .Where(m => m.Type == movie.Type && m.Category == movie.Category && m.Id != movie.Id)
                .ToList();

            ViewBag.Related = related;
            return View(movie);
        }

        // ============================
        // ⭐ 4. ADIM: Favoriye ekleme
        // ============================

        // POST: /Movie/AddToFavorites
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToFavorites(int movieId)
        {
            // 1) Kullanıcı doğrulama (sen daha önce Session "user" ile login tutuyordun)
            var username = HttpContext.Session.GetString("user");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Auth");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == username);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            // 2) Film var mı
            var movie = await _context.Movies.FindAsync(movieId);
            if (movie == null)
                return NotFound();

            // 3) Zaten favoride mi?
            var already = await _context.Set<UserFavorite>()
                .AnyAsync(f => f.UserId == user.Id && f.MovieId == movieId);

            if (!already)
            {
                _context.Set<UserFavorite>().Add(new UserFavorite
                {
                    UserId = user.Id,
                    MovieId = movieId
                });
                await _context.SaveChangesAsync();
                TempData["Message"] = "Favorilere eklendi.";
            }
            else
            {
                TempData["Message"] = "Bu film zaten favorilerinde.";
            }

            // Detaya geri dön
            return RedirectToAction("Details", new { id = movieId });
        }

        // GET: /Movie/MyFavorites
        public async Task<IActionResult> MyFavorites()
        {
            var username = HttpContext.Session.GetString("user");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Auth");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == username);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var favIds = await _context.Set<UserFavorite>()
                .Where(f => f.UserId == user.Id)
                .Select(f => f.MovieId)
                .ToListAsync();

            var movies = await _context.Movies
                .Where(m => favIds.Contains(m.Id))
                .ToListAsync();

            // Aynı kart tasarımını kullanmak istersen "MoviesList" view’ını tekrar kullanabiliriz
            return View("MoviesList", movies);
        }
    }
}
