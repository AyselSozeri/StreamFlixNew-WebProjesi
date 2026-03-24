
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using StreamFlix.Data;
using System.Linq;

namespace StreamFlix.Controllers
{
    public class WatchlistController : Controller
    {
        private readonly AppDbContext _context;

        public WatchlistController(AppDbContext context)
        {
            _context = context;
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

            var movies = _context.Movies
                .Where(m => movieIds.Contains(m.Id))
                .ToList();

            return View("MyWatchlist", movies);
        }
    }
}
