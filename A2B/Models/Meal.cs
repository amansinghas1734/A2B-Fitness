using System;
using System.Collections.Generic;

namespace A2B.Models;

public partial class Meal
{
    public int Mid { get; set; }

    public string? Mname { get; set; }

    public long? Calories { get; set; }

    public int? Protein { get; set; }

    public int? SatFat { get; set; }

    public int? Carbs { get; set; }

    public int? Fiber { get; set; }

    public int? Sugar { get; set; }

    public int? UnsatFat { get; set; }

    public int? Amount { get; set; }

    public int? Uid { get; set; }

    public DateOnly? TDate { get; set; }

    public virtual User? UidNavigation { get; set; }
}
