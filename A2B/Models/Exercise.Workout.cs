using System;
using System.Collections.Generic;
namespace A2B.Models;

// Extra columns for the Exercise model, in their own partial file so re-scaffolding
// the database never overwrites them. Needs the columns from MIGRATION_ADD_WORKOUT.sql.
//
// How the existing columns are used:
//   Reps           = the reference reps for ONE set (e.g. 10)
//   CaloriesBurned = kcal burned by ONE set of that many reps
// When you log e.g. 3 sets of 12 reps the calories scale proportionally:
//   kcal = CaloriesBurned x sets x (reps / Reps)
public partial class Exercise
{
    /// <summary>Owner of this exercise. NULL = shared exercise visible to everyone.</summary>
    public int? Uid { get; set; }

    /// <summary>Chest, Back, Legs, Shoulders, Arms, Core, Cardio ...</summary>
    public string? MuscleGroup { get; set; }
}
