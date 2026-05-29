using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindApi.Data;
using NorthwindApi.Models;

namespace NorthwindApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueriesController : ControllerBase
{
    private readonly NorthwindContext _context;

    public QueriesController(NorthwindContext context)
    {
        _context = context;
    }

    [HttpGet("city-report")]
    public async Task<ActionResult<IEnumerable<CityReportResult>>> GetCityReport()
    {
        var result = await _context.customers
            .Where(c => c.City != null)
            .Select(c => new { City = c.City!, CustomerCount = 1, EmployeeCount = 0 })
            .Concat(_context.employees
                .Where(e => e.City != null)
                .Select(e => new { City = e.City!, CustomerCount = 0, EmployeeCount = 1 }))
            .GroupBy(x => x.City)
            .Select(g => new CityReportResult
            {
                City = g.Key,
                CustomerCount = g.Sum(x => x.CustomerCount),
                EmployeeCount = g.Sum(x => x.EmployeeCount)
            })
            .OrderBy(x => x.City)
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("shipper-freight")]
    public async Task<ActionResult<IEnumerable<ShipperFreightResult>>> GetShipperFreight()
    {
        var result = await _context.shippers
            .GroupJoin(
                _context.orders,
                shipper => shipper.ShipperID,
                order => order.ShipVia,
                (shipper, orders) => new ShipperFreightResult
                {
                    CompanyName = shipper.CompanyName,
                    TotalFreight = Math.Round(orders.Sum(order => order.Freight) ?? 0m)
                })
            .OrderBy(x => x.CompanyName)
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("orders-first-of-month")]
    public async Task<ActionResult<IEnumerable<order>>> GetOrdersFirstOfMonth()
    {
        var result = await _context.orders
            .Where(o => o.OrderDate.HasValue && o.OrderDate.Value.Day == 1)
            .OrderBy(o => o.OrderDate)
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("customers-per-country")]
    public async Task<ActionResult<IEnumerable<CountryCustomerCountResult>>> GetCustomersPerCountry()
    {
        var result = await _context.customers
            .GroupBy(c => c.Country)
            .Select(g => new CountryCustomerCountResult
            {
                Country = g.Key,
                CustomerCount = g.Count()
            })
            .OrderByDescending(x => x.CustomerCount)
            .ThenBy(x => x.Country)
            .ToListAsync();

        return Ok(result);
    }
}
