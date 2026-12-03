using System;
using System.Collections.Generic;

namespace NorthwindORM.Models;

public partial class ShippersLog
{
    public int LogId { get; set; }

    public int ShipperId { get; set; }

    public string? CompanyName { get; set; }

    public DateTime? DateAdded { get; set; }
}
