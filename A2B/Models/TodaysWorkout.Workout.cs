using System;
using System.Collections.Generic;
namespace A2B.Models;

// Extra column for TodaysWorkout, in its own partial file so re-scaffolding never overwrites it.
// Needs the column from MIGRATION_ADD_WORKOUT.sql.
public partial class TodaysWorkout
{
    /// <summary>The kind of training day: Push, Pull, Legs, Shoulders, Cardio, Rest, or any custom name.</summary>
    public string? DayType { get; set; }
}
