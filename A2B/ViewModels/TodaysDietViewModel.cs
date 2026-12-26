using System.Text.Json;
using A2B.Models;

namespace A2B.ViewModels
{
    public class TodaysDietViewModel
    {
        public TodaysDiet?  ExistingDiet  { get; set; }
        public List<Meal>   ExistingMeals { get; set; } = new();

        // The user's ideal daily targets from the Profile page. 0 = not set.
        public long IdealCalories { get; set; }   // long, to match Ideal.Calories
        public int IdealProtein  { get; set; }
        public int IdealCarbs    { get; set; }
        public int IdealSatFat   { get; set; }
        public int IdealUnsatFat { get; set; }
        public int IdealFiber    { get; set; }
        public int IdealSugar    { get; set; }
        public int IdealFat      => IdealSatFat + IdealUnsatFat;
        public bool HasAnyIdeal  => IdealCalories + IdealProtein + IdealCarbs + IdealSatFat
                                    + IdealUnsatFat + IdealFiber + IdealSugar > 0;

        /// <summary>
        /// Pre-serialised JSON for the Razor view to inject into JS.
        /// Shape per element: { mid, name, calories, protein, carbs,
        ///                      satFat, unsatFat, fiber, sugar, amount }
        /// </summary>
        public string MealsJson => JsonSerializer.Serialize(
            ExistingMeals.Select(m => new
            {
                mid      = m.Mid,
                name     = m.Mname ?? "",
                calories = m.Calories ?? 0,
                protein  = m.Protein  ?? 0,
                carbs    = m.Carbs    ?? 0,
                satFat   = m.SatFat   ?? 0,
                unsatFat = m.UnsatFat ?? 0,
                fiber    = m.Fiber    ?? 0,
                sugar    = m.Sugar    ?? 0,
                amount   = m.Amount   ?? 0,
            }),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );
    }
}
