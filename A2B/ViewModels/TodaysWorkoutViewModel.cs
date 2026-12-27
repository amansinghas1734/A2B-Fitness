namespace A2B.ViewModels
{
    public class TodaysWorkoutViewModel
    {
        /// <summary>
        /// One JSON document the page script reads on load:
        /// { exercises: [...], today: {...}, history: [...], tags: [...] }
        /// Built in DietController.TodaysWorkout so the page always opens with data from the database.
        /// </summary>
        public string InitialJson { get; set; } = "{}";
    }
}
