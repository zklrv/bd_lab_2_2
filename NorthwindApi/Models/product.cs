using System;
using System.Collections.Generic;

namespace NorthwindApi.Models;

public partial class product
{
    public int ProductID { get; set; }

    public string ProductName { get; set; } = null!;

    public string? QuantityPerUnit { get; set; }

    public decimal? UnitPrice { get; set; }

    public short? UnitsInStock { get; set; }

    public ulong Discontinued { get; set; }
}
