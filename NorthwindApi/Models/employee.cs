using System;
using System.Collections.Generic;

namespace NorthwindApi.Models;

public partial class employee
{
    public int EmployeeID { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? Title { get; set; }

    public string? City { get; set; }

    public string? Country { get; set; }

    public virtual ICollection<order> orders { get; set; } = new List<order>();
}
