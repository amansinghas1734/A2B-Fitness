using System;
using System.Collections.Generic;

namespace A2B.Models;

public partial class User
{
    public int Uid { get; set; }

    public string? Username { get; set; }

    public string? Name { get; set; }

    public int? Age { get; set; }

    public string? Email { get; set; }

    public int? Height { get; set; }

    public int? CurrWeight { get; set; }

    public int? TarWeight { get; set; }

    public int? FatPerc { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();

    public virtual ICollection<Meal> Meals { get; set; } = new List<Meal>();

    public virtual ICollection<Reciepe> Reciepes { get; set; } = new List<Reciepe>();

    public virtual ICollection<TodaysDiet> TodaysDiets { get; set; } = new List<TodaysDiet>();

    public virtual ICollection<TodaysWorkout> TodaysWorkouts { get; set; } = new List<TodaysWorkout>();

    public virtual ICollection<WorkoutEntry> WorkoutEntries { get; set; } = new List<WorkoutEntry>();
}
