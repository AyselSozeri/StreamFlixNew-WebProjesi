using Microsoft.AspNetCore.Mvc;
using StreamFlix.Models;
using StreamFlix.Data;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;

namespace StreamFlix.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AuthController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("user", user.Name);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Geçersiz e-posta veya şifre!";
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }

            return View(user);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("user");
            return RedirectToAction("Index", "Home");
        }

        // ✅ PROFİL GÖRÜNTÜLEME (GET)
        public IActionResult Profile()
        {
            var username = HttpContext.Session.GetString("user");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login");

            var user = _context.Users.FirstOrDefault(u => u.Name == username);
            return View(user);
        }

        // ✅ PROFİL GÜNCELLEME (POST) + RESİM YÜKLEME
        [HttpPost]
        public IActionResult Profile(User updatedUser, IFormFile uploadImage)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Id == updatedUser.Id);
            if (existingUser != null)
            {
                // Bio güncelle
                existingUser.Bio = updatedUser.Bio;

                // Eğer yeni URL girilmişse onu kaydet
                if (!string.IsNullOrEmpty(updatedUser.ProfilePictureUrl))
                {
                    existingUser.ProfilePictureUrl = updatedUser.ProfilePictureUrl;
                }

                // ✅ Dosya yükleme işlemi
                if (uploadImage != null && uploadImage.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = Path.GetFileName(uploadImage.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        uploadImage.CopyTo(stream);
                    }

                    // Resmin URL'sini kaydet
                    existingUser.ProfilePictureUrl = "/uploads/" + fileName;
                }

                _context.SaveChanges();
                ViewBag.Message = "Profil başarıyla güncellendi!";
            }

            return View(existingUser);
        }
    }
}
