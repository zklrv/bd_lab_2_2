DROP DATABASE IF EXISTS northwind_source;
CREATE DATABASE northwind_source CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE northwind_source;

CREATE TABLE customers (
    CustomerID CHAR(5) NOT NULL,
    CompanyName VARCHAR(40) NOT NULL,
    ContactName VARCHAR(30) NULL,
    ContactTitle VARCHAR(30) NULL,
    Address VARCHAR(60) NULL,
    City VARCHAR(15) NULL,
    Region VARCHAR(15) NULL,
    PostalCode VARCHAR(10) NULL,
    Country VARCHAR(15) NULL,
    Phone VARCHAR(24) NULL,
    Fax VARCHAR(24) NULL,
    PRIMARY KEY (CustomerID)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE employees (
    EmployeeID INT NOT NULL AUTO_INCREMENT,
    LastName VARCHAR(20) NOT NULL,
    FirstName VARCHAR(10) NOT NULL,
    Title VARCHAR(30) NULL,
    City VARCHAR(15) NULL,
    Country VARCHAR(15) NULL,
    PRIMARY KEY (EmployeeID)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE shippers (
    ShipperID INT NOT NULL AUTO_INCREMENT,
    CompanyName VARCHAR(40) NOT NULL,
    Phone VARCHAR(24) NULL,
    PRIMARY KEY (ShipperID)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE products (
    ProductID INT NOT NULL AUTO_INCREMENT,
    ProductName VARCHAR(40) NOT NULL,
    QuantityPerUnit VARCHAR(20) NULL,
    UnitPrice DECIMAL(10,2) NULL,
    UnitsInStock SMALLINT NULL,
    Discontinued BIT NOT NULL DEFAULT b'0',
    PRIMARY KEY (ProductID)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE orders (
    OrderID INT NOT NULL AUTO_INCREMENT,
    CustomerID CHAR(5) NULL,
    EmployeeID INT NULL,
    OrderDate DATETIME NULL,
    RequiredDate DATETIME NULL,
    ShippedDate DATETIME NULL,
    ShipVia INT NULL,
    Freight DECIMAL(10,2) NULL,
    ShipName VARCHAR(40) NULL,
    ShipAddress VARCHAR(60) NULL,
    ShipCity VARCHAR(15) NULL,
    ShipRegion VARCHAR(15) NULL,
    ShipPostalCode VARCHAR(10) NULL,
    ShipCountry VARCHAR(15) NULL,
    PRIMARY KEY (OrderID),
    CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerID) REFERENCES customers(CustomerID),
    CONSTRAINT FK_Orders_Employees FOREIGN KEY (EmployeeID) REFERENCES employees(EmployeeID),
    CONSTRAINT FK_Orders_Shippers FOREIGN KEY (ShipVia) REFERENCES shippers(ShipperID)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO customers (CustomerID, CompanyName, ContactName, ContactTitle, Address, City, Region, PostalCode, Country, Phone, Fax) VALUES
('ALFKI', 'Alfreds Futterkiste', 'Maria Anders', 'Sales Representative', 'Obere Str. 57', 'Berlin', NULL, '10115', 'Germany', '030-0074321', '030-0076545'),
('ANATR', 'Ana Trujillo Emparedados y helados', 'Ana Trujillo', 'Owner', 'Avda. de la Constitución 2222', 'México D.F.', NULL, '05021', 'Mexico', '(5) 555-4729', '(5) 555-3745'),
('AROUT', 'Around the Horn', 'Thomas Hardy', 'Sales Representative', '120 Hanover Sq.', 'London', NULL, 'WA1 1DP', 'UK', '(171) 555-7788', '(171) 555-6750'),
('BERGS', 'Berglunds snabbköp', 'Christina Berglund', 'Order Administrator', 'Berguvsvägen 8', 'Luleå', NULL, 'S-958 22', 'Sweden', '0921-12 34 65', '0921-12 34 67'),
('BLAUS', 'Blauer See Delikatessen', 'Hanna Moos', 'Sales Representative', 'Forsterstr. 57', 'Mannheim', NULL, '68306', 'Germany', '0621-08460', '0621-08924');

INSERT INTO employees (LastName, FirstName, Title, City, Country) VALUES
('Davolio', 'Nancy', 'Sales Representative', 'Seattle', 'USA'),
('Fuller', 'Andrew', 'Vice President, Sales', 'Tacoma', 'USA'),
('Leverling', 'Janet', 'Sales Representative', 'Seattle', 'USA'),
('Peacock', 'Margaret', 'Sales Representative', 'London', 'UK'),
('Buchanan', 'Steven', 'Sales Manager', 'London', 'UK');

INSERT INTO shippers (CompanyName, Phone) VALUES
('Speedy Express', '(503) 555-9831'),
('United Package', '(503) 555-3199'),
('Federal Shipping', '(503) 555-9931');

INSERT INTO products (ProductName, QuantityPerUnit, UnitPrice, UnitsInStock, Discontinued) VALUES
('Chai', '10 boxes x 20 bags', 18.00, 39, b'0'),
('Chang', '24 - 12 oz bottles', 19.00, 17, b'0'),
('Aniseed Syrup', '12 - 550 ml bottles', 10.00, 13, b'0');

INSERT INTO orders (CustomerID, EmployeeID, OrderDate, RequiredDate, ShippedDate, ShipVia, Freight, ShipName, ShipAddress, ShipCity, ShipRegion, ShipPostalCode, ShipCountry) VALUES
('ALFKI', 1, '1997-01-01 00:00:00', '1997-01-29 00:00:00', '1997-01-06 00:00:00', 1, 29.46, 'Alfreds Futterkiste', 'Obere Str. 57', 'Berlin', NULL, '10115', 'Germany'),
('ANATR', 3, '1997-01-15 00:00:00', '1997-02-12 00:00:00', '1997-01-22 00:00:00', 2, 11.61, 'Ana Trujillo Emparedados y helados', 'Avda. de la Constitución 2222', 'México D.F.', NULL, '05021', 'Mexico'),
('AROUT', 4, '1997-02-01 00:00:00', '1997-03-01 00:00:00', '1997-02-10 00:00:00', 2, 65.83, 'Around the Horn', '120 Hanover Sq.', 'London', NULL, 'WA1 1DP', 'UK'),
('BERGS', 5, '1997-02-12 00:00:00', '1997-03-12 00:00:00', '1997-02-19 00:00:00', 3, 22.98, 'Berglunds snabbköp', 'Berguvsvägen 8', 'Luleå', NULL, 'S-958 22', 'Sweden'),
('BLAUS', 4, '1997-03-01 00:00:00', '1997-03-29 00:00:00', '1997-03-05 00:00:00', 1, 41.34, 'Blauer See Delikatessen', 'Forsterstr. 57', 'Mannheim', NULL, '68306', 'Germany');
