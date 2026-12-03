using System;
using System.Collections.Generic;

namespace NorthwindORM.Models;

public partial class CityStatistic
{
    public string? City { get; set; }

    public int? Customers { get; set; }

    public int? Employees { get; set; }
}
