using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using A2B.Models;
using A2B.Data;
using A2B.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace A2B.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET /
        public IActionResult Index()
        {
            // If already logged in, redirect to the diet dashboard
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Diet");

            return View(new DashboardViewModel());
        }

        // POST /Home/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                TempData["Error"] = "Please fill in all fields.";
                TempData["OpenModal"] = "login";
                return RedirectToAction("Index");
            }

            var hashedPassword = HashPassword(password);
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == hashedPassword);

            if (user == null)
            {
                TempData["Error"] = "Invalid username or password.";
                TempData["OpenModal"] = "login";
                return RedirectToAction("Index");
            }

            await SignInUser(user);
            return RedirectToAction("Index", "Diet");
        }

        // POST /Home/Signup
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Signup(User model, string password)
        {
            if (string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.Username) ||
                string.IsNullOrWhiteSpace(model.Name) ||
                string.IsNullOrWhiteSpace(password))
            {
                TempData["SignupError"] = "Name, username, email and password are required.";
                TempData["OpenModal"] = "signup";
                return RedirectToAction("Index");
            }

            if (password.Length < 6)
            {
                TempData["SignupError"] = "Password must be at least 6 characters.";
                TempData["OpenModal"] = "signup";
                return RedirectToAction("Index");
            }

            bool emailTaken = await _context.Users.AnyAsync(u => u.Email == model.Email);
            if (emailTaken)
            {
                TempData["SignupError"] = "An account with that email already exists.";
                TempData["OpenModal"] = "signup";
                return RedirectToAction("Index");
            }

            bool usernameTaken = await _context.Users.AnyAsync(u => u.Username == model.Username);
            if (usernameTaken)
            {
                TempData["SignupError"] = "That username is already taken.";
                TempData["OpenModal"] = "signup";
                return RedirectToAction("Index");
            }

            var newUser = new User
            {
                Username = model.Username.Trim(),
                Name = model.Name.Trim(),
                Email = model.Email.Trim().ToLower(),
                Password = HashPassword(password),
                Age = model.Age,
                Height = model.Height,
                CurrWeight = model.CurrWeight,
                TarWeight = model.TarWeight,
                FatPerc = model.FatPerc
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            // Auto-login after signup
            await SignInUser(newUser);
            return RedirectToAction("Index", "Diet");
        }

        // POST /Home/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index");
        }

        // ── Helpers ──────────────────────────────────────────

        private async Task SignInUser(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Uid.ToString()),
                new Claim(ClaimTypes.Name,           user.Username ?? user.Email ?? ""),
                new Claim(ClaimTypes.Email,          user.Email ?? ""),
                new Claim("FullName",                user.Name ?? "")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14)
                });
        }

        /// <summary>SHA-256 hash — replace with BCrypt for production.</summary>
        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}
