using System.Text.Json;
using A2B.Models;

namespace A2B.ViewModels
{
    public class TodaysDietViewModel
    {
        public TodaysDiet? ExistingDiet { get; set; }
        public List<Meal> ExistingMeals { get; set; } = new();

        /// <summary>
        /// Pre-serialised JSON for the Razor view to inject into JS.
        /// Shape per element: { mid, name, calories, protein, carbs,
        ///                      satFat, unsatFat, fiber, sugar, amount }
        /// </summary>
        public string MealsJson => JsonSerializer.Serialize(
            ExistingMeals.Select(m => new
            {
                mid = m.Mid,
                name = m.Mname ?? "",
                calories = m.Calories ?? 0,
                protein = m.Protein ?? 0,
                carbs = m.Carbs ?? 0,
                satFat = m.SatFat ?? 0,
                unsatFat = m.UnsatFat ?? 0,
                fiber = m.Fiber ?? 0,
                sugar = m.Sugar ?? 0,
                amount = m.Amount ?? 0,
            }),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );
    }
}
