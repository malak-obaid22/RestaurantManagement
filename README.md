# Restaurant Management System (.NET 8 Web API)

A layered ASP.NET Core Web API for running one restaurant: menu and recipes, kitchen stock and suppliers,
tables and reservations, orders from the table to the kitchen to the cashier, payments, customers with
loyalty points, and staff accounts with roles.

Built for the .NET Core final project (domain 3: Full Restaurant Management System).

## Contents

- [Solution structure](#solution-structure)
- [How to run](#how-to-run)
- [Seed logins](#seed-logins)
- [Database](#database)
- [Endpoints](#endpoints)
- [Search, filter, sort and paging](#search-filter-sort-and-paging)
- [Response format and errors](#response-format-and-errors)
- [Security](#security)
- [Logging](#logging)
- [Tests and Postman](#tests-and-postman)
- [Requirement checklist](#requirement-checklist)
- [Known limits](#known-limits)
- [Upload to GitHub](#upload-to-github)

## Solution structure

```
RestaurantManagement.sln
src/
  RestaurantManagement.API             Controllers, middleware (errors, request logging), JWT, Swagger, Program.cs, appsettings.json
  RestaurantManagement.Core            Entities, DTOs, enums, interfaces (repositories + services), exceptions, settings
  RestaurantManagement.Infrastructure  Service layer: business rules, DTO mapping, JWT + refresh tokens, password hashing
  RestaurantManagement.DataAccess      AppDbContext, Fluent API configurations, migrations, seed data, repositories, unit of work
database/RestaurantManagementDb.sql    Full SQL script (schema + seed data) made from the migrations
postman/                               Postman collection (152 requests with tests)
tests/api_tests.py                     The same 152 requests as an automatic test run
docs/TEST-RESULTS.md                   Result of the last real test run, request by request
```

Project references follow the layers:

| Project | References |
|---|---|
| Core | nothing (no framework code, only plain classes and interfaces) |
| DataAccess | Core |
| Infrastructure | Core |
| API | Core, Infrastructure, DataAccess (only to register them in DI) |

Services depend on interfaces from Core (`IUnitOfWork`, `ICurrentUserService`, `ITokenService` ...), never on the
DbContext, so each layer can change without touching the others.

## How to run

Requirements: Visual Studio 2022 (17.8 or newer) or the .NET 8 SDK, and SQL Server (LocalDB, Express or full).

1. Open `RestaurantManagement.sln` in Visual Studio.
2. Check the connection string in `src/RestaurantManagement.API/appsettings.json`.
   The default uses LocalDB, which comes with Visual Studio:
   `Server=(localdb)\MSSQLLocalDB;Database=RestaurantManagementDb;Trusted_Connection=True;TrustServerCertificate=True`
   For SQL Server Express use `Server=.\SQLEXPRESS;...`
3. Set `RestaurantManagement.API` as the startup project and press F5.
   On first start the API applies the migrations and the seed data by itself (`Database:MigrateOnStartup = true`).
4. Swagger opens at `https://localhost:7025/swagger` (or `http://localhost:5149/swagger`).
   Call `POST /api/auth/login`, copy `accessToken`, press **Authorize** and paste it.

From the command line instead:

```
dotnet tool restore
dotnet ef database update -p src/RestaurantManagement.DataAccess -s src/RestaurantManagement.API
dotnet run --project src/RestaurantManagement.API --launch-profile http
```

Before using it for real, change `Jwt:Key` (at least 32 characters, for example with
`dotnet user-secrets set "Jwt:Key" "<long random value>"`) and the seed passwords.

## Seed logins

| Role | Email | Password |
|---|---|---|
| Admin | admin@restaurant.local | Admin@1234 |
| Manager | manager@restaurant.local | Manager@1234 |
| Cashier | cashier@restaurant.local | Cashier@1234 |
| Chef | chef@restaurant.local | Chef@1234 |
| Waiter | waiter@restaurant.local | Waiter@1234 |
| Customer | customer@restaurant.local | Customer@1234 |

The seed also adds 5 categories, 10 menu items with recipes, 12 ingredients, 3 suppliers, 8 tables,
4 customers, 3 reservations, 3 orders with 7 order lines and 2 payments.

## Database

Code first with EF Core 8 and SQL Server. 15 tables (plus `__EFMigrationsHistory`):

| Table | What it holds | Relationships |
|---|---|---|
| Roles | Admin, Manager, Cashier, Chef, Waiter, Customer | 1:M Users |
| Users | Login accounts (hashed passwords) | M:1 Roles, 1:1 Employees, 1:1 Customers, 1:M RefreshTokens |
| RefreshTokens | SHA-256 hashes of refresh tokens | M:1 Users |
| Employees | Position, phone, salary, hire date | **1:1 Users** (unique UserId) |
| Customers | Name, phone, loyalty points | optional **1:1 Users**, 1:M Reservations, 1:M Orders |
| Categories | Menu sections | 1:M MenuItems |
| MenuItems | Dishes and drinks | M:1 Categories, **M:M Ingredients**, **M:M Orders** |
| Ingredients | Stock, reorder level, cost | M:1 Suppliers, M:M MenuItems |
| MenuItemIngredients | Recipe lines (quantity per portion) | join table, composite key |
| Suppliers | Who delivers the ingredients | 1:M Ingredients |
| DiningTables | Number, seats, location, status | 1:M Reservations, 1:M Orders |
| Reservations | Customer, table, time, party size, status | M:1 Customers, M:1 DiningTables |
| Orders | Number, type, status, subtotal, tax, total, rowversion | M:1 Customers, DiningTables, Users; **1:1 Payments** |
| OrderItems | Order lines (quantity, price at order time) | join table Orders and MenuItems |
| Payments | Amount, method, who received it, points awarded | **1:1 Orders** (unique OrderId), M:1 Users |

Constraints: primary and foreign keys, unique indexes (emails, phones, names, table numbers, order numbers,
one payment per order, one employee per user), check constraints (prices above 0, quantities above 0, stock
not negative, seats above 0 ...), max lengths, decimal precision, and delete rules chosen per relation
(for example deleting a supplier keeps its ingredients and sets their supplier to NULL).
Order numbers (`ORD-yyyyMMdd-NNNN`) come from the `OrderNumbers` SQL sequence, so two cashiers never get the same number.

Two ways to create the database:

- Migrations: `src/RestaurantManagement.DataAccess/Migrations` (applied automatically on start-up, or with `dotnet ef database update`).
- SQL script: `database/RestaurantManagementDb.sql` (schema + seed, safe to run twice). Create an empty database and run it in SSMS or with `sqlcmd`.

## Endpoints

All routes start with `/api`. Every module has Get all (with search, filters, sort, paging), Get by id, Create, Update and Delete.

| Module | Route | Read | Create / Update | Delete |
|---|---|---|---|---|
| Auth | `/auth/register`, `/auth/login`, `/auth/refresh`, `/auth/logout`, `/auth/me` | public / logged in | | |
| Roles | `/roles` | Admin | Admin | Admin (not built-in roles) |
| Users | `/users` | Admin | Admin | Admin |
| Employees | `/employees` | Admin, Manager | Admin, Manager | Admin |
| Customers | `/customers` | Admin, Manager, Cashier, Waiter | same | Admin, Manager |
| Categories | `/categories` | everyone | Admin, Manager | Admin, Manager |
| Menu items | `/menu-items` | everyone | Admin, Manager | Admin, Manager |
| Ingredients | `/ingredients` | Admin, Manager, Chef | Admin, Manager, Chef | Admin, Manager |
| Suppliers | `/suppliers` | Admin, Manager | Admin, Manager | Admin, Manager |
| Tables | `/tables` | all staff | Admin, Manager | Admin, Manager |
| Reservations | `/reservations` | all staff, Customer (own only) | Admin, Manager, Cashier, Waiter, Customer (own) | Admin, Manager |
| Orders | `/orders`, `PATCH /orders/{id}/status` | all staff | Admin, Manager, Cashier, Waiter | Admin, Manager |
| Payments | `/payments` | Admin, Manager, Cashier | create: Admin, Manager, Cashier; update: Admin, Manager | Admin (refund) |

Business rules worth knowing:

- Order prices always come from the menu, never from the client. Tax comes from `Restaurant:TaxRate` (16%).
- Order flow: Pending, Preparing, Ready, Served, then Paid when a payment is recorded. Pending or Preparing orders can be Cancelled. The Chef can only set Preparing and Ready. Orders can be edited only while Pending.
- A dine-in order needs a table and marks it Occupied; the table is set Available again when its last open order is paid or cancelled.
- A payment must cover the total (change is returned in `changeDue`), adds loyalty points, and marks the order Paid. Deleting a payment is a refund: the order goes back to Served, its table is busy again, and exactly the points that payment gave are taken back.
- Orders have a rowversion and customer points a concurrency check: if two people change the same order (or the same customer's points) at the same moment, the second one gets 409 and must reload.
- Reservations check the table exists, is in service, has enough seats, the time is in the future, and that no other active booking is within 120 minutes (`Restaurant:ReservationSlotMinutes`). The same checks run again when a cancelled booking is restored.
- Things that would break history cannot be deleted (a menu item that was ordered, a user who took orders, a category with items ...); the API answers 409 with what to do instead.

## Search, filter, sort and paging

Every list endpoint takes:

| Query | Meaning |
|---|---|
| `search` | text search over the main text fields of that module |
| `page`, `pageSize` | paging (pageSize 1 to 100, default 10) |
| `sortBy`, `sortDirection` | sort field (only allowed names, otherwise 400 with the list) and `asc` / `desc` |
| module filters | for example `/menu-items?categoryId=3&minPrice=30&maxPrice=70&isAvailable=true` |

Examples:

```
GET /api/menu-items?search=chicken&sortBy=price&sortDirection=desc&page=1&pageSize=5
GET /api/ingredients?lowStockOnly=true
GET /api/orders?status=Paid&from=2026-12-01&to=2026-12-31&minTotal=100&sortBy=total&sortDirection=desc
GET /api/reservations?status=Confirmed&diningTableId=6
GET /api/employees?minSalary=3000&maxSalary=7000&sortBy=hireDate
```

List answers carry `items`, `page`, `pageSize`, `totalCount`, `totalPages`, `hasPrevious`, `hasNext`.

## Response format and errors

Every answer, good or bad, has the same shape:

```json
{ "success": true, "message": "Order created.", "data": { }, "errors": [] }
{ "success": false, "message": "Validation failed.", "data": null, "errors": ["Price: The field Price must be between 0.01 and 100000."] }
```

Status codes: 200, 201 (created, with a Location header), 400 (validation or a broken business rule),
401 (no token, bad or expired token, wrong password), 403 (wrong role), 404 (not found), 409 (duplicate or
in use), 500 (unexpected; logged, details shown only in Development).

The global `ExceptionHandlingMiddleware` turns exceptions into this shape. Invalid model state, 401 and 403
from the JWT handler and unknown routes use it too.

## Security

- JWT access tokens (HMAC-SHA256, 30 minutes) with the user id, email, name and role.
- Refresh tokens: 64 random bytes, only their SHA-256 hash is stored, valid 7 days, rotated on every use.
  Using an old (already rotated) refresh token revokes all refresh tokens of that user; access tokens already
  issued still expire on their own within 30 minutes.
- Passwords hashed with ASP.NET Core Identity `PasswordHasher` (PBKDF2 with HMAC-SHA512, 100,000 iterations, random salt).
- Role-based authorization with `[Authorize(Roles = ...)]` on every controller and action.
- Public register always creates a new Customer. If the phone number is already on file it answers 409 instead of linking that record, so nobody can take over another customer's bookings by typing their phone number. Staff accounts are created by an Admin.
- Every request to a protected endpoint also checks the database: if the user was disabled, deleted or given another role, the old token is refused at once (401), not after 30 minutes.
- Outside Development the API refuses to start while `Jwt:Key` still has the placeholder value.
- An admin cannot deactivate, demote or delete their own account. Changing a password, role or active flag revokes that user's refresh tokens.
- Login gives the same message for an unknown email and a wrong password.

## Logging

Serilog writes to the console and to `src/RestaurantManagement.API/Logs/restaurant-YYYYMMDD.log` (one file per day, kept 14 days).

- Request logging: `RequestLoggingMiddleware` writes one line per request with method, path, status code, time in ms and user id
  (Warning for 4xx, Error for 5xx). The query string is left out so search text is not stored.
- Error logging: handled errors as Warning, unexpected exceptions as Error with the stack trace.
- Business events: order status changes, payments, refunds, refresh token reuse.

## Tests and Postman

`postman/RestaurantManagement.postman_collection.json` has 152 requests in 14 folders, each with tests
(status code, `success` flag and the important values). Import it in Postman, start the API, and use
**Run collection**. The folders run in order: `01 Auth` logs in every role and saves the tokens.
The collection makes unique emails, phones and dates on each run, so it can be run many times.

The same 152 requests run automatically with Python 3 (no extra packages):

```
python tests/api_tests.py run
```

Last result on a fresh database (SQL Server, .NET 8.0.428): **152 of 152 passed**, then 152 of 152 again on a second run.
The full list is in [docs/TEST-RESULTS.md](docs/TEST-RESULTS.md).

The collection file itself was also run outside Postman with Node 22 (`node tests/run_postman_collection.js`,
a small stand-in for Postman's `pm` object): 152 requests, 388 test assertions, 0 failed.

## Requirement checklist

| Requirement | Where |
|---|---|
| API, Core, Infrastructure, DataAccess projects | `src/` |
| .NET 8 Web API, EF Core code first, SQL Server | `*.csproj`, `AppDbContext`, `Migrations/` |
| LINQ | services (search, filters, projections in `Mapping/Projections.cs`) |
| Dependency injection | `AddDataAccess`, `AddInfrastructure` extension methods, constructor injection everywhere |
| Repository pattern + unit of work | `DataAccess/Repositories`, interfaces in `Core/Interfaces/Repositories` |
| Service layer | `Infrastructure/Services`, shared steps in `CrudServiceBase` |
| DTOs and DTO mapping | `Core/Dtos`, `Infrastructure/Mapping/Projections.cs` |
| JWT, login, register, roles | `AuthController`, `AuthService`, `TokenService`, `AuthExtensions` |
| Refresh token (bonus) | `/api/auth/refresh`, `RefreshTokens` table, rotation and reuse detection |
| Password hashing (bonus) | `PasswordHasherService` (PBKDF2) |
| Logging (request + error) | `RequestLoggingMiddleware`, `ExceptionHandlingMiddleware`, Serilog in `appsettings.json` |
| Global exception middleware | `ExceptionHandlingMiddleware` |
| Configuration (appsettings.json) | `Jwt`, `Restaurant`, `Database`, `Serilog` sections, bound to `JwtSettings` / `RestaurantSettings` with validation |
| Pagination, search, sorting, filtering | `QueryParameters`, module `*Query` classes, `QueryableExtensions` |
| 12+ tables, PK/FK, 1:1, 1:M, M:M, constraints | 15 tables, see [Database](#database) |
| Migrations, seed data | `Migrations/`, `Seed/SeedData.cs` |
| SOLID | single-purpose classes; open for new modules through `CrudServiceBase` (template method); services depend on interfaces |
| Swagger (bonus) | `/swagger`, with Bearer authorize button and XML comments |
| SQL backup or migrations | `database/RestaurantManagementDb.sql` and `Migrations/` |
| Postman collection | `postman/` |

## Known limits

- Two reservations for the same table sent at exactly the same moment are checked one after the other, not under a
  database lock, so in a rare race both could be saved. A per-table lock (for example `sp_getapplock`) would close this.
- Orders do not take ingredients out of stock yet; stock is updated by the chef or manager. Linking stock to orders
  (take out when the kitchen starts, put back on cancel) is the natural next step.
- Table status (Occupied / Available) is worked out per order. If the last two open orders of one table are paid at
  exactly the same moment, the table can stay Occupied until someone changes it by hand.
- Refresh token rotation uses a conditional update, so only one of two simultaneous refreshes succeeds, but the
  reuse check and the new token are not in one database transaction.
- The seed logins (and the development `Jwt:Key`) are for testing and grading. A real deployment should change those
  passwords right after the first start, or remove the demo users from the seed.
- An order can have at most 50 lines, so its total always stays under the payment limit.

## Upload to GitHub

In Visual Studio: **Git > Create Git Repository**, choose GitHub, give the repository a name and press **Create and Push**.

Or from a terminal in this folder:

```
git init
git add .
git commit -m "Restaurant Management System final project"
git branch -M main
git remote add origin https://github.com/<your-user>/RestaurantManagement.git
git push -u origin main
```

`bin/`, `obj/` and `Logs/` are ignored by `.gitignore`.
