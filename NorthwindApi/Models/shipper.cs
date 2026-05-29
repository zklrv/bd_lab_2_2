using System;
using System.Collections.Generic;

namespace NorthwindApi.Models;

public partial class shipper
{
    public int ShipperID { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? Phone { get; set; }

    public virtual ICollection<order> orders { get; set; } = new List<order>();
}
