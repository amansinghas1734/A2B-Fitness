using A2B.Models;

namespace A2B.ViewModels
{
    public class DashboardViewModel
    {
        public const int PageSize = 10;

        /// <summary>The (max 10) TodaysDiet rows for the current page, newest first.</summary>
        public List<TodaysDiet> Rows { get; set; } = new();

        public int Page         { get; set; } = 1;
        public int TotalPages   { get; set; } = 1;
        public int TotalRecords { get; set; }

        /// <summary>
        /// JSON for the graph dialog (all tracked days, oldest to newest, capped at the
        /// latest 365). Shape: { labels:[], calories:[], protein:[], carbs:[],
        /// satFat:[], unsatFat:[], fiber:[], sugar:[] }
        /// </summary>
        public string ChartJson { get; set; } = "{}";

        public int FirstShown => TotalRecords == 0 ? 0 : (Page - 1) * PageSize + 1;
        public int LastShown  => Math.Min(Page * PageSize, TotalRecords);
    }
}
