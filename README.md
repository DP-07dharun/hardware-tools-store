# Hardware & Tools Store

A full-stack e-commerce web application built with **C#, ASP.NET Core 10, Entity Framework Core and SQL Server**.
Customers register, browse a catalog of 25 tools, fill a cart and check out; staff manage products, stock and orders.

The solution is split into two independent applications — a **REST Web API** that owns the database and an
**MVC website** that talks to it only over HTTP — the same layering used by real-world service architectures.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%2B%20Web%20API-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-Code%20First-6DB33F)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap&logoColor=white)

![Catalog](docs/screenshots/03-catalog.png)

## Highlights

- **Two-tier backend separation** — the website has no database access; every read and write goes through the Web API with a typed `HttpClient`.
- **Code-First database** — five related tables defined as C# classes, created and evolved with **EF Core migrations** (no hand-written SQL), applied automatically on startup.
- **Safe checkout** — the API recalculates totals from current prices (never trusts the browser), snapshots the unit price on each order line, and creates the customer, order, order lines and stock updates in **one transaction**.
- **No overselling** — products carry a SQL Server `rowversion` for **optimistic concurrency**, so two simultaneous checkouts can't sell the same last item.
- **Accounts & roles** — customer registration/login with passwords hashed by ASP.NET Core's `PasswordHasher` (PBKDF2), cookie authentication, a **fallback policy** that protects every page by default, and separate *Customer* / *Admin* roles.
- **Clean API surface** — DTOs with data-annotation validation, consistent error messages, `201 Created` / `409 Conflict` semantics, and interactive **Swagger** docs.

## Features

| Customers | Administrators |
|---|---|
| Register and log in | Separate staff login |
| Browse 25 products in 4 categories, filter and search | Add, edit and delete products (with images) |
| Product pages with price and live stock | Manage categories |
| Session shopping cart (quantities capped by stock) | Adjust stock levels |
| Checkout pre-filled from the account | View every order and its lines |
| "My orders" history, with the delivery status | Mark an order as delivered, or cancel it (stock is restored) |

## Screenshots

| Login | Product details |
|---|---|
| ![Login](docs/screenshots/01-login.png) | ![Details](docs/screenshots/04-product-details.png) |
| **Cart** | **My orders** |
| ![Cart](docs/screenshots/05-cart.png) | ![My orders](docs/screenshots/06-my-orders.png) |
| **Admin – products & stock** | **Admin – orders** |
| ![Admin products](docs/screenshots/07-admin-products.png) | ![Admin orders](docs/screenshots/08-admin-orders.png) |
| **Swagger API docs** | **Registration** |
| ![Swagger](docs/screenshots/09-swagger.png) | ![Register](docs/screenshots/02-register.png) |

## Architecture

```mermaid
flowchart LR
    B[Web browser] -->|HTML pages| W["HardwareToolsStore.Web<br/>ASP.NET Core MVC<br/>cookie auth, session cart"]
    W -->|"HTTP / JSON<br/>(HttpClient)"| A["HardwareToolsStore.API<br/>ASP.NET Core Web API<br/>validation, business rules"]
    A -->|EF Core| D[(SQL Server)]
    S[Swagger / Postman] -.->|test| A
```

## Data model

```mermaid
erDiagram
    Category ||--o{ Product : contains
    Customer ||--o{ Order : places
    Order ||--|{ OrderItem : contains
    Product ||--o{ OrderItem : "appears in"

    Category { int Id string Name }
    Product { int Id string Name string Description decimal Price int StockQuantity string ImageUrl int CategoryId }
    Customer { int Id string FullName string Email string Address string PasswordHash }
    Order { int Id datetime OrderDate decimal TotalAmount datetime DeliveredAt int CustomerId }
    OrderItem { int Id int OrderId int ProductId int Quantity decimal UnitPrice }
```

`OrderItem` resolves the many-to-many relationship between orders and products and stores the price paid at checkout.

## API endpoints

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/auth/register` | Create a customer account |
| `POST` | `/api/auth/login` | Verify credentials, return the customer |
| `GET` | `/api/products?categoryId=&search=` | List / filter products |
| `GET` `POST` `PUT` `DELETE` | `/api/products/{id}` | Product CRUD |
| `GET` `POST` `PUT` `DELETE` | `/api/categories/{id}` | Category CRUD |
| `GET` `POST` `PUT` `DELETE` | `/api/customers/{id}` | Customer CRUD |
| `GET` | `/api/orders?customerId=` | List orders (optionally for one customer) |
| `POST` | `/api/orders` | Checkout: create order, update stock |
| `POST` | `/api/orders/{id}/deliver` | Mark an order as delivered |
| `DELETE` | `/api/orders/{id}` | Cancel order, restore stock (not once delivered) |

Try them in Swagger at `http://localhost:5293/swagger` or with [`HardwareToolsStore.API.http`](HardwareToolsStore.API/HardwareToolsStore.API.http).

## Getting started

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download) and SQL Server — either LocalDB (installed with Visual Studio) or Docker.

```bash
git clone https://github.com/DP-07dharun/hardware-tools-store.git
cd hardware-tools-store
```

**Database** — the default connection string uses LocalDB, so nothing to configure. To use Docker instead:

```bash
docker run -d --name hardwaretools-sql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<YourStrong!Passw0rd>" -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
dotnet user-secrets set "ConnectionStrings:StoreDb" "Server=localhost,1433;Database=HardwareToolsStoreDb;User Id=sa;Password=<YourStrong!Passw0rd>;TrustServerCertificate=True;" --project HardwareToolsStore.API
```

**Run** both projects (two terminals), or in Visual Studio set both as startup projects and press F5:

```bash
dotnet run --project HardwareToolsStore.API   # http://localhost:5293/swagger
dotnet run --project HardwareToolsStore.Web   # http://localhost:5200
```

On first start the API applies the migrations and seeds the categories, 25 products and a demo customer.

### Demo accounts (development only)

| Role | Login | Where it's configured |
|---|---|---|
| Customer | `lucas.martin@example.com` / `Lucas@Tools2026` | `HardwareToolsStore.API/appsettings.Development.json` |
| Admin | `admin` / `ChangeMe123!` (via *Staff / admin login*) | `HardwareToolsStore.Web/appsettings.json` |

Or simply create a new account on the registration page.

## Project structure

```
HardwareToolsStore.API/          REST API — owns the database
  Controllers/                   Auth, Products, Categories, Customers, Orders
  Data/StoreDbContext.cs         EF Core model, relationships, seed data
  Dtos/                          Request/response contracts with validation
  Migrations/                    Code-First migrations
  Models/                        Entity classes
HardwareToolsStore.Web/          MVC website — no database access
  Controllers/                   Account, Products, Cart, Admin
  Services/StoreApiClient.cs     Typed HttpClient wrapper around the API
  Views/                         Razor views (Bootstrap 5)
  wwwroot/images/products/       Product illustrations
docs/screenshots/                README images
```

## Possible next steps

- Protect the API itself with JWT bearer tokens (today the website enforces roles)
- Move admin accounts into the database with ASP.NET Core Identity
- Unit and integration tests (xUnit + `WebApplicationFactory`)
- Paging and sorting in the catalog; product image uploads
- Containerise both apps with Docker Compose

## Author

**Dharun Arunan** — [github.com/DP-07dharun](https://github.com/DP-07dharun)

Built as part of the *Web-centric development and ASP.NET* course, Master ILTN (2026–2027).
