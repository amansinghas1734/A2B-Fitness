using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using A2B.Models;
using A2B.Helpers;
using A2B.ViewModels;
using A2B.Data;

namespace A2B.Controllers
{
    [Authorize]
    public class DietController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DietController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET /Diet?page=1
        // Dashboard: CTA cards + paged history of saved days (10 per page, newest first)
        // + the data behind the graph dialog.
        public async Task<IActionResult> Index(int page = 1)
        {
            var uid   = User.GetUserId();
            var query = _context.TodaysDiets.Where(d => d.Uid == uid);

            var total      = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)DashboardViewModel.PageSize));
            page = Math.Clamp(page, 1, totalPages);

            var rows = await query
                .OrderByDescending(d => d.TDate)
                .Skip((page - 1) * DashboardViewModel.PageSize)
                .Take(DashboardViewModel.PageSize)
                .ToListAsync();

            // Graph: latest 365 tracked days, shown oldest -> newest
            var chartRows = await query
                .OrderByDescending(d => d.TDate)
                .Take(365)
                .ToListAsync();
            chartRows.Reverse();

            var chartJson = JsonSerializer.Serialize(new
            {
                labels   = chartRows.Select(d => d.TDate.ToString("dd MMM yyyy")),
                calories = chartRows.Select(d => d.Calories ?? 0),
                protein  = chartRows.Select(d => d.Protein  ?? 0),
                carbs    = chartRows.Select(d => d.Carbs    ?? 0),
                satFat   = chartRows.Select(d => d.SatFat   ?? 0),
                unsatFat = chartRows.Select(d => d.UnsatFat ?? 0),
                fiber    = chartRows.Select(d => d.Fiber    ?? 0),
                sugar    = chartRows.Select(d => d.Sugar    ?? 0),
            });

            return View(new DashboardViewModel
            {
                Rows         = rows,
                Page         = page,
                TotalPages   = totalPages,
                TotalRecords = total,
                ChartJson    = chartJson,
            });
        }

        // ───────────────────────── ITEMS ──────────────────────────────────────

        public async Task<IActionResult> Items()
        {
            var uid   = User.GetUserId();
            var items = await _context.Items
                .Where(i => i.Uid == uid).OrderBy(i => i.Name).ToListAsync();
            return View(items);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(Item model, IFormFile? Photo, string? ReturnUrl)
        {
            var uid = User.GetUserId();
            if (uid == null) return RedirectToAction("Index", "Home");
            if (string.IsNullOrWhiteSpace(model.Name))
            { TempData["Error"] = "Item name is required."; return Redirect(ReturnUrl ?? "/Diet"); }

            await SavePhoto(Photo);
            _context.Items.Add(new Item {
                Name=model.Name.Trim(), Calories=model.Calories, Protein=model.Protein,
                Carbs=model.Carbs, SatFat=model.SatFat, UnsatFat=model.UnsatFat,
                Fiber=model.Fiber, Sugar=model.Sugar, Amount=model.Amount, Uid=uid,
            });
            await _context.SaveChangesAsync();
            TempData["Success"] = $"✓ \"{model.Name.Trim()}\" added!";
            return Redirect(ReturnUrl ?? "/Diet");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditItem(Item model, string? ReturnUrl)
        {
            var uid  = User.GetUserId();
            var item = await _context.Items.FirstOrDefaultAsync(i => i.Iid == model.Iid && i.Uid == uid);
            if (item == null) { TempData["Error"] = "Item not found."; return Redirect(ReturnUrl ?? "/Diet/Items"); }
            item.Name=model.Name?.Trim()??item.Name; item.Calories=model.Calories; item.Protein=model.Protein;
            item.Carbs=model.Carbs; item.SatFat=model.SatFat; item.UnsatFat=model.UnsatFat;
            item.Fiber=model.Fiber; item.Sugar=model.Sugar; item.Amount=model.Amount;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"✓ \"{item.Name}\" updated!";
            return Redirect(ReturnUrl ?? "/Diet/Items");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(int iid)
        {
            var uid  = User.GetUserId();
            var item = await _context.Items.FirstOrDefaultAsync(i => i.Iid == iid && i.Uid == uid);
            if (item != null) { _context.Items.Remove(item); await _context.SaveChangesAsync(); TempData["Success"] = "✓ Item deleted."; }
            return RedirectToAction("Items");
        }

        // ───────────────────────── RECIPES ────────────────────────────────────

        public async Task<IActionResult> Recipes()
        {
            var uid     = User.GetUserId();
            var recipes = await _context.Reciepes
                .Where(r => r.Uid == uid).OrderBy(r => r.Name).ToListAsync();
            return View(recipes);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRecipe(
            string Name, long? Calories, int? Protein, int? Carbs,
            int? SatFat, int? UnsatFat, int? Fiber, int? Sugar, int? Amount,
            string? ItemIds, string? ReturnUrl)
        {
            var uid = User.GetUserId();
            if (uid == null) return RedirectToAction("Index", "Home");
            if (string.IsNullOrWhiteSpace(Name))
            { TempData["Error"] = "Recipe name is required."; return Redirect(ReturnUrl ?? "/Diet"); }
            _context.Reciepes.Add(new Reciepe {
                Name=Name.Trim(), Calories=Calories??0, Protein=Protein??0, Carbs=Carbs??0,
                SatFat=SatFat??0, UnsatFat=UnsatFat??0, Fiber=Fiber??0, Sugar=Sugar??0,
                Amount=Amount, Uid=uid,
            });
            await _context.SaveChangesAsync();
            TempData["Success"] = $"✓ Recipe \"{Name.Trim()}\" saved!";
            return Redirect(ReturnUrl ?? "/Diet");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRecipe(
            int Rid, string Name, long? Calories, int? Protein, int? Carbs,
            int? SatFat, int? UnsatFat, int? Fiber, int? Sugar, int? Amount, string? ReturnUrl)
        {
            var uid    = User.GetUserId();
            var recipe = await _context.Reciepes.FirstOrDefaultAsync(r => r.Rid == Rid && r.Uid == uid);
            if (recipe == null) { TempData["Error"] = "Recipe not found."; return Redirect(ReturnUrl ?? "/Diet/Recipes"); }
            recipe.Name=Name?.Trim()??recipe.Name; recipe.Calories=Calories??0; recipe.Protein=Protein??0;
            recipe.Carbs=Carbs??0; recipe.SatFat=SatFat??0; recipe.UnsatFat=UnsatFat??0;
            recipe.Fiber=Fiber??0; recipe.Sugar=Sugar??0; recipe.Amount=Amount;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"✓ Recipe \"{recipe.Name}\" updated!";
            return Redirect(ReturnUrl ?? "/Diet/Recipes");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRecipe(int rid)
        {
            var uid    = User.GetUserId();
            var recipe = await _context.Reciepes.FirstOrDefaultAsync(r => r.Rid == rid && r.Uid == uid);
            if (recipe != null) { _context.Reciepes.Remove(recipe); await _context.SaveChangesAsync(); TempData["Success"] = "✓ Recipe deleted."; }
            return RedirectToAction("Recipes");
        }

        // ───────────────────────── SEARCH JSON ────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> SearchItems(string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return Json(Array.Empty<object>());
            var uid = User.GetUserId();
            var items = await _context.Items
                .Where(i => (i.Uid == uid || i.Uid == null) && i.Name != null && i.Name.Contains(q))
                .OrderBy(i => i.Name).Take(20)
                .Select(i => new { iid=i.Iid, name=i.Name, calories=i.Calories??0, protein=i.Protein??0,
                    carbs=i.Carbs??0, satFat=i.SatFat??0, unsatFat=i.UnsatFat??0, fiber=i.Fiber??0,
                    sugar=i.Sugar??0, amount=i.Amount??100 })
                .ToListAsync();
            return Json(items);
        }

        [HttpGet]
        public async Task<IActionResult> SearchRecipes(string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return Json(Array.Empty<object>());
            var uid = User.GetUserId();
            var recipes = await _context.Reciepes
                .Where(r => r.Uid == uid && r.Name != null && r.Name.Contains(q))
                .OrderBy(r => r.Name).Take(20)
                .Select(r => new { rid=r.Rid, name=r.Name, calories=r.Calories??0, protein=r.Protein??0,
                    carbs=r.Carbs??0, satFat=r.SatFat??0, unsatFat=r.UnsatFat??0, fiber=r.Fiber??0,
                    sugar=r.Sugar??0, amount=r.Amount??0 })
                .ToListAsync();
            return Json(recipes);
        }

        // ───────────────────────── TODAY'S DIET ───────────────────────────────

        // GET /Diet/TodaysDiet
        public async Task<IActionResult> TodaysDiet()
        {
            var uid   = User.GetUserId();
            var today = DateOnly.FromDateTime(DateTime.Today);

            // Fetch the day-level totals row (TodaysDiet table)
            var existingDiet = await _context.TodaysDiets
                .FirstOrDefaultAsync(d => d.Uid == uid && d.TDate == today);

            // Fetch today's meals using the TDate column on the Meal model.
            // Prerequisite: run MIGRATION_ADD_TDATE.sql then add
            //   public DateOnly TDate { get; set; }  to Models/Meal.cs
            var todaysMeals = await _context.Meals
                .Where(m => m.Uid == uid && m.Tdate == today)
                .OrderBy(m => m.Mid)
                .ToListAsync();

            // The user's ideal daily targets (Ideal table, set on the Profile page) shown beside today's totals
            var ideal = await _context.Ideals.AsNoTracking().FirstOrDefaultAsync(i => i.Uid == uid);

            return View(new TodaysDietViewModel
            {
                ExistingDiet  = existingDiet,
                ExistingMeals = todaysMeals,
                IdealCalories = ideal?.Calories ?? 0,
                IdealProtein  = ideal?.Protein  ?? 0,
                IdealCarbs    = ideal?.Carbs    ?? 0,
                IdealSatFat   = ideal?.SatFat   ?? 0,
                IdealUnsatFat = ideal?.UnsatFat ?? 0,
                IdealFiber    = ideal?.Fiber    ?? 0,
                IdealSugar    = ideal?.Sugar    ?? 0,
            });
        }

        // POST /Diet/SaveTodaysDiet
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveTodaysDiet(
            long? Calories, int? Protein, int? Carbs,
            int? SatFat, int? UnsatFat, int? Fiber, int? Sugar,
            string? MealsJson)
        {
            var uid   = User.GetUserId();
            if (uid == null) return RedirectToAction("Index", "Home");
            var today = DateOnly.FromDateTime(DateTime.Today);

            // ── Upsert TodaysDiet row ─────────────────────────────────────────
            var diet = await _context.TodaysDiets
                .FirstOrDefaultAsync(d => d.Uid == uid && d.TDate == today);
            if (diet == null)
            {
                diet = new TodaysDiet { Uid = uid, TDate = today };
                _context.TodaysDiets.Add(diet);
            }
            diet.Calories = Calories ?? 0; diet.Protein  = Protein  ?? 0;
            diet.Carbs    = Carbs    ?? 0; diet.SatFat   = SatFat   ?? 0;
            diet.UnsatFat = UnsatFat ?? 0; diet.Fiber    = Fiber    ?? 0;
            diet.Sugar    = Sugar    ?? 0;

            // ── Delete today's stale meals, then re-insert ────────────────────
            // This is the cleanest upsert: delete-and-reinsert avoids needing
            // to track individual Mid values from JS.
            if (!string.IsNullOrWhiteSpace(MealsJson))
            {
                var dtos = JsonSerializer.Deserialize<List<MealSaveDto>>(
                    MealsJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (dtos != null)
                {
                    // Remove all of today's saved meals
                    var existingMeals = await _context.Meals
                        .Where(m => m.Uid == uid && m.Tdate == today)
                        .ToListAsync();
                    _context.Meals.RemoveRange(existingMeals);

                    // Re-insert from current JS state
                    foreach (var d in dtos)
                    {
                        _context.Meals.Add(new Meal {
                            Mname    = d.Name,
                            Calories = d.Calories ?? 0,
                            Protein  = d.Protein  ?? 0,
                            Carbs    = d.Carbs    ?? 0,
                            SatFat   = d.SatFat   ?? 0,
                            UnsatFat = d.UnsatFat ?? 0,
                            Fiber    = d.Fiber    ?? 0,
                            Sugar    = d.Sugar    ?? 0,
                            Amount   = d.Amount   ?? 0,
                            Uid      = uid,
                            Tdate    = today,
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "✓ Today's diet saved!";
            return RedirectToAction("TodaysDiet");
        }

        // ───────────────────────── HELPERS ────────────────────────────────────

        private async Task<string?> SavePhoto(IFormFile? photo)
        {
            if (photo == null || photo.Length == 0) return null;
            if (photo.Length > 5 * 1024 * 1024) return null;
            var allowed = new[] { "image/jpeg", "image/png", "image/webp" };
            if (!allowed.Contains(photo.ContentType.ToLower())) return null;
            var dir  = Path.Combine(_env.WebRootPath, "uploads", "items");
            Directory.CreateDirectory(dir);
            var name = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
            using var s = new FileStream(Path.Combine(dir, name), FileMode.Create);
            await photo.CopyToAsync(s);
            return $"/uploads/items/{name}";
        }
    }

    internal sealed class MealSaveDto
    {
        public int?    DbMid    { get; set; }
        public string? Name     { get; set; }
        public long?   Calories { get; set; }
        public int?    Protein  { get; set; }
        public int?    Carbs    { get; set; }
        public int?    SatFat   { get; set; }
        public int?    UnsatFat { get; set; }
        public int?    Fiber    { get; set; }
        public int?    Sugar    { get; set; }
        public int?    Amount   { get; set; }
    }
}
