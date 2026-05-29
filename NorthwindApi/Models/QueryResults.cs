namespace NorthwindApi.Models;

public class CityReportResult
{
    public string? City { get; set; }

    public int CustomerCount { get; set; }

    public int EmployeeCount { get; set; }
}

public class ShipperFreightResult
{
    public string CompanyName { get; set; } = null!;

    public decimal TotalFreight { get; set; }
}

public class CountryCustomerCountResult
{
    public string? Country { get; set; }

    public int CustomerCount { get; set; }
}
