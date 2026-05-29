using NorthwindApi.Models;

namespace NorthwindApi.Data;

public static class NorthwindSeeder
{
    public static async Task SeedAsync(NorthwindContext context)
    {
        if (context.customers.Any())
        {
            return;
        }

        var customers = new[]
        {
            new customer { CustomerID = "ALFKI", CompanyName = "Alfreds Futterkiste", ContactName = "Maria Anders", ContactTitle = "Sales Representative", Address = "Obere Str. 57", City = "Berlin", PostalCode = "10115", Country = "Germany", Phone = "030-0074321", Fax = "030-0076545" },
            new customer { CustomerID = "ANATR", CompanyName = "Ana Trujillo Emparedados y helados", ContactName = "Ana Trujillo", ContactTitle = "Owner", Address = "Avda. de la Constitución 2222", City = "México D.F.", PostalCode = "05021", Country = "Mexico", Phone = "(5) 555-4729", Fax = "(5) 555-3745" },
            new customer { CustomerID = "AROUT", CompanyName = "Around the Horn", ContactName = "Thomas Hardy", ContactTitle = "Sales Representative", Address = "120 Hanover Sq.", City = "London", PostalCode = "WA1 1DP", Country = "UK", Phone = "(171) 555-7788", Fax = "(171) 555-6750" },
            new customer { CustomerID = "BERGS", CompanyName = "Berglunds snabbköp", ContactName = "Christina Berglund", ContactTitle = "Order Administrator", Address = "Berguvsvägen 8", City = "Luleå", PostalCode = "S-958 22", Country = "Sweden", Phone = "0921-12 34 65", Fax = "0921-12 34 67" },
            new customer { CustomerID = "BLAUS", CompanyName = "Blauer See Delikatessen", ContactName = "Hanna Moos", ContactTitle = "Sales Representative", Address = "Forsterstr. 57", City = "Mannheim", PostalCode = "68306", Country = "Germany", Phone = "0621-08460", Fax = "0621-08924" }
        };

        var employees = new[]
        {
            new employee { EmployeeID = 1, LastName = "Davolio", FirstName = "Nancy", Title = "Sales Representative", City = "Seattle", Country = "USA" },
            new employee { EmployeeID = 2, LastName = "Fuller", FirstName = "Andrew", Title = "Vice President, Sales", City = "Tacoma", Country = "USA" },
            new employee { EmployeeID = 3, LastName = "Leverling", FirstName = "Janet", Title = "Sales Representative", City = "Seattle", Country = "USA" },
            new employee { EmployeeID = 4, LastName = "Peacock", FirstName = "Margaret", Title = "Sales Representative", City = "London", Country = "UK" },
            new employee { EmployeeID = 5, LastName = "Buchanan", FirstName = "Steven", Title = "Sales Manager", City = "London", Country = "UK" }
        };

        var shippers = new[]
        {
            new shipper { ShipperID = 1, CompanyName = "Speedy Express", Phone = "(503) 555-9831" },
            new shipper { ShipperID = 2, CompanyName = "United Package", Phone = "(503) 555-3199" },
            new shipper { ShipperID = 3, CompanyName = "Federal Shipping", Phone = "(503) 555-9931" }
        };

        var products = new[]
        {
            new product { ProductID = 1, ProductName = "Chai", QuantityPerUnit = "10 boxes x 20 bags", UnitPrice = 18.00m, UnitsInStock = 39, Discontinued = 0 },
            new product { ProductID = 2, ProductName = "Chang", QuantityPerUnit = "24 - 12 oz bottles", UnitPrice = 19.00m, UnitsInStock = 17, Discontinued = 0 },
            new product { ProductID = 3, ProductName = "Aniseed Syrup", QuantityPerUnit = "12 - 550 ml bottles", UnitPrice = 10.00m, UnitsInStock = 13, Discontinued = 0 }
        };

        var orders = new[]
        {
            new order { OrderID = 1, CustomerID = "ALFKI", EmployeeID = 1, OrderDate = new DateTime(1997, 1, 1), RequiredDate = new DateTime(1997, 1, 29), ShippedDate = new DateTime(1997, 1, 6), ShipVia = 1, Freight = 29.46m, ShipName = "Alfreds Futterkiste", ShipAddress = "Obere Str. 57", ShipCity = "Berlin", ShipPostalCode = "10115", ShipCountry = "Germany" },
            new order { OrderID = 2, CustomerID = "ANATR", EmployeeID = 3, OrderDate = new DateTime(1997, 1, 15), RequiredDate = new DateTime(1997, 2, 12), ShippedDate = new DateTime(1997, 1, 22), ShipVia = 2, Freight = 11.61m, ShipName = "Ana Trujillo Emparedados y helados", ShipAddress = "Avda. de la Constitución 2222", ShipCity = "México D.F.", ShipPostalCode = "05021", ShipCountry = "Mexico" },
            new order { OrderID = 3, CustomerID = "AROUT", EmployeeID = 4, OrderDate = new DateTime(1997, 2, 1), RequiredDate = new DateTime(1997, 3, 1), ShippedDate = new DateTime(1997, 2, 10), ShipVia = 2, Freight = 65.83m, ShipName = "Around the Horn", ShipAddress = "120 Hanover Sq.", ShipCity = "London", ShipPostalCode = "WA1 1DP", ShipCountry = "UK" },
            new order { OrderID = 4, CustomerID = "BERGS", EmployeeID = 5, OrderDate = new DateTime(1997, 2, 12), RequiredDate = new DateTime(1997, 3, 12), ShippedDate = new DateTime(1997, 2, 19), ShipVia = 3, Freight = 22.98m, ShipName = "Berglunds snabbköp", ShipAddress = "Berguvsvägen 8", ShipCity = "Luleå", ShipPostalCode = "S-958 22", ShipCountry = "Sweden" },
            new order { OrderID = 5, CustomerID = "BLAUS", EmployeeID = 4, OrderDate = new DateTime(1997, 3, 1), RequiredDate = new DateTime(1997, 3, 29), ShippedDate = new DateTime(1997, 3, 5), ShipVia = 1, Freight = 41.34m, ShipName = "Blauer See Delikatessen", ShipAddress = "Forsterstr. 57", ShipCity = "Mannheim", ShipPostalCode = "68306", ShipCountry = "Germany" }
        };

        await context.customers.AddRangeAsync(customers);
        await context.employees.AddRangeAsync(employees);
        await context.shippers.AddRangeAsync(shippers);
        await context.products.AddRangeAsync(products);
        await context.orders.AddRangeAsync(orders);
        await context.SaveChangesAsync();
    }
}
