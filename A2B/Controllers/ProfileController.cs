using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using A2B.Models;
using A2B.Helpers;
using A2B.Data;

namespace A2B.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProfileController(ApplicationDbContext context) { _context = context; }

        // GET /Profile
        public async Task<IActionResult> Index()
        {
            var uid = User.GetUserId();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Uid == uid);
            if (user == null) return RedirectToAction("Index", "Home");
            return View(user);
        }

        // POST /Profile/UpdateInfo
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateInfo(
            string? Username, string? Name, string? Email,
            int? Height, int? CurrWeight, int? TarWeight, int? FatPerc, int? Age)
        {
            var uid = User.GetUserId();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Uid == uid);
            if (user == null) return RedirectToAction("Index", "Home");

            if (!string.IsNullOrWhiteSpace(Username) && Username.Trim() != user.Username)
            {
                if (await _context.Users.AnyAsync(u => u.Username == Username.Trim() && u.Uid != uid))
                { TempData["Error"] = "That username is already taken."; return RedirectToAction("Index"); }
            }
            if (!string.IsNullOrWhiteSpace(Email) && Email.Trim().ToLower() != user.Email)
            {
                if (await _context.Users.AnyAsync(u => u.Email == Email.Trim().ToLower() && u.Uid != uid))
                { TempData["Error"] = "An account with that email already exists."; return RedirectToAction("Index"); }
            }

            user.Username = string.IsNullOrWhiteSpace(Username) ? user.Username : Username.Trim();
            user.Name = string.IsNullOrWhiteSpace(Name) ? user.Name : Name.Trim();
            user.Email = string.IsNullOrWhiteSpace(Email) ? user.Email : Email.Trim().ToLower();
            user.Height = Height ?? user.Height;
            user.CurrWeight = CurrWeight ?? user.CurrWeight;
            user.TarWeight = TarWeight ?? user.TarWeight;
            user.FatPerc = FatPerc ?? user.FatPerc;
            user.Age = Age ?? user.Age;

            await _context.SaveChangesAsync();
            await RefreshCookie(user);
            TempData["Success"] = "✓ Profile updated!";
            return RedirectToAction("Index");
        }

        // POST /Profile/ChangePassword
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            var uid = User.GetUserId();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Uid == uid);
            if (user == null) return RedirectToAction("Index", "Home");

            if (string.IsNullOrWhiteSpace(CurrentPassword) || string.IsNullOrWhiteSpace(NewPassword) || string.IsNullOrWhiteSpace(ConfirmPassword))
            { TempData["PwError"] = "All fields are required."; return RedirectToAction("Index"); }

            if (user.Password != HashPassword(CurrentPassword))
            { TempData["PwError"] = "Current password is incorrect."; return RedirectToAction("Index"); }

            if (NewPassword.Length < 6)
            { TempData["PwError"] = "New password must be at least 6 characters."; return RedirectToAction("Index"); }

            if (NewPassword != ConfirmPassword)
            { TempData["PwError"] = "New passwords do not match."; return RedirectToAction("Index"); }

            user.Password = HashPassword(NewPassword);
            await _context.SaveChangesAsync();
            TempData["PwSuccess"] = "✓ Password changed!";
            return RedirectToAction("Index");
        }

        private async Task RefreshCookie(User user)
        {
            var claims = new List<Claim> {
                new(ClaimTypes.NameIdentifier, user.Uid.ToString()),
                new(ClaimTypes.Name,           user.Username ?? user.Email ?? ""),
                new(ClaimTypes.Email,          user.Email ?? ""),
                new("FullName",                user.Name ?? ""),
            };
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
                new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14) });
        }

        private static string HashPassword(string p)
        {
            using var sha = SHA256.Create();
            return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(p))).ToLower();
        }
    }
}
