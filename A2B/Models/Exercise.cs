using System;
using System.Collections.Generic;

namespace A2B.Models;

public partial class Exercise
{
    public int Eid { get; set; }

    public string? Ename { get; set; }

    public int Reps { get; set; }

    public long? CaloriesBurned { get; set; }
}
