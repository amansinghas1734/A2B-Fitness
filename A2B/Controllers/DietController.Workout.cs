using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using A2B.Models;
using A2B.Helpers;
using A2B.ViewModels;

namespace A2B.Controllers
{
    // Today's Workout: exercise library, today's log, day types (Push / Pull / Legs ...), history.
    // Part of DietController so the existing /Diet/TodaysWorkout nav link keeps working.
    public partial class DietController
    {
        private static readonly string[] DefaultDayTypes =
            { "Push", "Pull", "Legs", "Shoulders", "Arms", "Core", "Cardio", "Full Body", "Rest" };

        private static readonly JsonSerializerOptions WorkoutJson =
            new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true };

        // ───────────────────────── GET /Diet/TodaysWorkout ─────────────────────────
        public async Task<IActionResult> TodaysWorkout()
        {
            var uid   = User.GetUserId();
            var today = DateOnly.FromDateTime(DateTime.Today);

            // The exercise library: the user's own exercises + any shared ones (Uid null)
            var exercises = await _context.Exercises.AsNoTracking()
                .Where(e => e.Uid == uid || e.Uid == null)
                .OrderBy(e => e.Ename)
                .Select(e => new ExerciseJson(e.Eid, e.Ename ?? "", e.MuscleGroup ?? "", e.Reps, e.CaloriesBurned ?? 0))
                .ToListAsync();

            // Latest 120 saved days (newest first), including today if it was saved
            var sessions = await _context.TodaysWorkouts.AsNoTracking()
                .Where(w => w.Uid == uid)
                .OrderByDescending(w => w.TDate)
                .Take(120)
                .ToListAsync();

            var fromDate = sessions.Count > 0 ? sessions.Min(s => s.TDate) : today;
            var entries = await _context.WorkoutEntries.AsNoTracking()
                .Where(w => w.Uid == uid && w.TDate >= fromDate)
                .OrderBy(w => w.Wid)
                .ToListAsync();
            var exerciseNames = await _context.Exercises.AsNoTracking()
                .Where(e => entries.Select(w => w.Eid).Contains(e.Eid))
                .GroupBy(e => e.Eid)
                .ToDictionaryAsync(g => g.Key, g => g.First().Ename ?? "Exercise");

            WorkoutSessionJson ToJson(TodaysWorkout s) => new(
                s.TDate.ToString("yyyy-MM-dd"),
                s.DayType ?? "",
                s.CaloriesBurned ?? 0,
                s.WorkoutDuration ?? 0,
                s.Steps ?? 0,
                entries.Where(e => e.TDate == s.TDate)
                       .Select(e => new WorkoutEntryJson(e.Eid, exerciseNames.GetValueOrDefault(e.Eid, "Exercise"),
                                                         e.Sets, e.Reps, e.Weight ?? 0m, e.CaloriesBurned ?? 0))
                       .ToList());

            var todaySession = sessions.FirstOrDefault(s => s.TDate == today);
            var todayJson = todaySession != null
                ? ToJson(todaySession)
                : new WorkoutSessionJson(today.ToString("yyyy-MM-dd"), "", 0, 0, 0, new List<WorkoutEntryJson>());

            // History = every saved day before today (today is what's being edited)
            var history = sessions.Where(s => s.TDate < today).Select(ToJson).ToList();

            // Day types: the defaults, then any custom ones this user has used before
            var tags = DefaultDayTypes.ToList();
            foreach (var t in sessions.Select(s => s.DayType).Where(t => !string.IsNullOrWhiteSpace(t)).Distinct())
                if (!tags.Contains(t!, StringComparer.OrdinalIgnoreCase)) tags.Add(t!);

            return View(new TodaysWorkoutViewModel
            {
                InitialJson = JsonSerializer.Serialize(new { exercises, today = todayJson, history, tags }, WorkoutJson),
            });
        }

        // ───────────────────────── POST /Diet/SaveTodaysWorkout ─────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveTodaysWorkout(
            string? DayType, long? WorkoutDuration, long? Steps, string? EntriesJson)
        {
            var uid = User.GetUserId();
            if (uid == null) return RedirectToAction("Index", "Home");
            var today = DateOnly.FromDateTime(DateTime.Today);

            // Read the lines the page sent and drop anything that isn't sensible
            var lines = new List<WorkoutEntryDto>();
            if (!string.IsNullOrWhiteSpace(EntriesJson))
            {
                try { lines = JsonSerializer.Deserialize<List<WorkoutEntryDto>>(EntriesJson, WorkoutJson) ?? new(); }
                catch (JsonException) { TempData["Error"] = "Could not read the workout data."; return RedirectToAction("TodaysWorkout"); }
            }
            lines = lines.Where(l => l.Eid > 0 && l.Sets is >= 1 and <= 100 && l.Reps is >= 1 and <= 1000).ToList();

            // Calories are worked out here from the exercise library, never trusted from the browser
            var eids = lines.Select(l => l.Eid).Distinct().ToList();
            var library = await _context.Exercises
                .Where(e => eids.Contains(e.Eid) && (e.Uid == uid || e.Uid == null))
                .ToDictionaryAsync(e => e.Eid);
            lines = lines.Where(l => library.ContainsKey(l.Eid)).ToList();

            // Replace today's logged lines (delete + re-insert keeps it simple and always matches the screen)
            var oldLines = await _context.WorkoutEntries.Where(w => w.Uid == uid && w.TDate == today).ToListAsync();
            _context.WorkoutEntries.RemoveRange(oldLines);

            long totalKcal = 0;
            foreach (var l in lines)
            {
                var kcal = CalcKcal(library[l.Eid], l.Sets, l.Reps);
                totalKcal += kcal;
                _context.WorkoutEntries.Add(new WorkoutEntry
                {
                    Uid = uid.Value, TDate = today, Eid = l.Eid, Sets = l.Sets, Reps = l.Reps,
                    Weight = Math.Clamp(l.Weight ?? 0m, 0m, 2000m), CaloriesBurned = kcal,
                });
            }

            // Upsert today's TodaysWorkout row
            var day = await _context.TodaysWorkouts.FirstOrDefaultAsync(d => d.Uid == uid && d.TDate == today);
            if (day == null)
            {
                day = new TodaysWorkout { Uid = uid, TDate = today };
                _context.TodaysWorkouts.Add(day);
            }
            var tag = DayType?.Trim();
            day.DayType         = string.IsNullOrEmpty(tag) ? null : (tag.Length > 40 ? tag[..40] : tag);
            day.WorkoutDuration = Math.Clamp(WorkoutDuration ?? 0, 0, 1440);
            day.Steps           = Math.Clamp(Steps ?? 0, 0, 200000);
            day.CaloriesBurned  = totalKcal;

            await _context.SaveChangesAsync();
            TempData["Success"] = "✓ Today's workout saved!";
            return RedirectToAction("TodaysWorkout");
        }

        // ───────────────────────── POST /Diet/AddExercise (JSON) ─────────────────────────
        // Called with fetch from the "create a new exercise" form so the page keeps unsaved work.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddExercise(string? Ename, string? MuscleGroup, int Reps, long? CaloriesBurned)
        {
            var uid = User.GetUserId();
            if (uid == null) return Unauthorized();

            var name = Ename?.Trim();
            if (string.IsNullOrEmpty(name)) return BadRequest(new { error = "Exercise name is required." });
            if (name.Length > 80) name = name[..80];

            if (await _context.Exercises.AnyAsync(e => e.Ename == name && (e.Uid == uid || e.Uid == null)))
                return BadRequest(new { error = "You already have an exercise with that name." });

            var group = MuscleGroup?.Trim();
            var ex = new Exercise
            {
                Ename          = name,
                MuscleGroup    = string.IsNullOrEmpty(group) ? null : (group.Length > 50 ? group[..50] : group),
                Reps           = Reps is >= 1 and <= 1000 ? Reps : 10,
                CaloriesBurned = Math.Clamp(CaloriesBurned ?? 0, 0, 100000),
                Uid            = uid,
            };
            _context.Exercises.Add(ex);
            await _context.SaveChangesAsync();

            return Json(new ExerciseJson(ex.Eid, ex.Ename ?? "", ex.MuscleGroup ?? "", ex.Reps, ex.CaloriesBurned ?? 0), WorkoutJson);
        }

        // kcal for a logged line = kcal per reference set x sets x (reps / reference reps)
        private static long CalcKcal(Exercise ex, int sets, int reps)
        {
            var perSet = ex.CaloriesBurned ?? 0;
            return ex.Reps > 0
                ? (long)Math.Round(perSet * (double)sets * reps / ex.Reps)
                : perSet * sets;
        }
    }

    // ── JSON shapes sent to the page ──
    internal sealed record ExerciseJson(int Eid, string Name, string MuscleGroup, int Reps, long Calories);
    internal sealed record WorkoutEntryJson(int Eid, string Name, int Sets, int Reps, decimal Weight, long Calories);
    internal sealed record WorkoutSessionJson(string Date, string DayType, long Calories, long Duration, long Steps,
                                              List<WorkoutEntryJson> Entries);

    // ── JSON shape the page sends back on save ──
    internal sealed class WorkoutEntryDto
    {
        public int      Eid    { get; set; }
        public int      Sets   { get; set; }
        public int      Reps   { get; set; }
        public decimal? Weight { get; set; }
    }
}
