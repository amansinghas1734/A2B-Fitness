using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace A2B.Models;

/// <summary>
/// One logged line of a workout: "Bench Press, 3 sets x 8 reps at 60 kg" on a given date.
/// This is what makes "what did I do on my last push day" and progress tracking possible.
/// Configured with data annotations so the scaffolded DbContext needs no edits.
/// </summary>
[Table("WorkoutEntries")]
public partial class WorkoutEntry
{
    [Key]
    public int Wid { get; set; }

    public int Uid { get; set; }

    public DateOnly TDate { get; set; }

    public int Eid { get; set; }

    public int Sets { get; set; }

    public int Reps { get; set; }

    /// <summary>Weight in kg. 0 / null means bodyweight.</summary>
    [Column(TypeName = "decimal(7,2)")]
    public decimal? Weight { get; set; }

    /// <summary>Calories for this line, worked out on save from the exercise's per-set value.</summary>
    public long? CaloriesBurned { get; set; }

    [ForeignKey(nameof(Uid))]
    public virtual User? UidNavigation { get; set; }
}
