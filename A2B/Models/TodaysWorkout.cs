using System;
using System.Collections.Generic;

namespace A2B.Models;

public partial class TodaysWorkout
{
    public DateOnly TDate { get; set; }

    public long? CaloriesBurned { get; set; }

    public long? WorkoutDuration { get; set; }

    public long? Steps { get; set; }

    public int? Uid { get; set; }

    public virtual User? UidNavigation { get; set; }
}
