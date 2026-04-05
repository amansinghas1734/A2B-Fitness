using A2B.Models;

namespace A2B.ViewModels
{
    public class TodaysDietViewModel
    {
        public TodaysDiet? ExistingDiet { get; set; }  // null if not yet saved today
        public List<Meal> ExistingMeals { get; set; } = new();
    }
}
