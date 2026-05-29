# bd_lab_2_2

Лабораторна робота №2.2: ASP.NET Core Web API + EF Core + Database First (Scaffolding / Reverse Engineering) для БД Northwind.

## Що реалізовано

- підключення до MySQL/MariaDB через **EF Core**
- **Database First**: моделі та `DbContext` згенеровані через `dotnet ef dbcontext scaffold`
- виведення даних через **Swagger**
- базові ендпоінти для таблиць:
  - `GET /api/customers`
  - `GET /api/orders`
  - `GET /api/products`
- 4 LINQ-запити:
  - `GET /api/queries/city-report`
  - `GET /api/queries/shipper-freight`
  - `GET /api/queries/orders-first-of-month`
  - `GET /api/queries/customers-per-country`
- 2 міграції:
  - `InitialCreate`
  - `AddCustomerNotes`

## Структура

```text
NorthwindApi/
├── Controllers/
├── Data/
├── Database/
├── Migrations/
├── Models/
├── Program.cs
└── appsettings.json
```

## Підготовка БД

У репозиторії є SQL-скрипт `NorthwindApi/Database/northwind-source.sql`, який створює невеликий Northwind-сумісний набір таблиць і тестових даних.

## Запуск

1. Підніміть MySQL/MariaDB.
2. Задайте рядок підключення через змінну середовища або відредагуйте `NorthwindApi/appsettings.json`:

```bash
export ConnectionStrings__NorthwindDb="server=127.0.0.1;port=3307;database=northwind_app;user=root;******"
```

або:

```json
{
  "ConnectionStrings": {
    "NorthwindDb": "server=127.0.0.1;port=3307;database=northwind_app;user=YOUR_DB_USER;******"
  }
}
```

3. Запустіть застосунок:

```bash
cd /tmp/workspace/zklrv/bd_lab_2_2/NorthwindApi
dotnet run
```

4. Відкрийте Swagger:

```text
http://localhost:5000/swagger
```

або адресу, яку покаже `dotnet run`.

## Міграції

Створення міграцій:

```bash
dotnet ef migrations add InitialCreate
dotnet ef migrations add AddCustomerNotes
```

Застосування:

```bash
dotnet ef database update
```

Після другої міграції до таблиці `customers` додається колонка `Notes`.