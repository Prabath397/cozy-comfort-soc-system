# Cozy Comfort SOC System

A service-oriented blanket ordering, inventory and fulfilment management system developed for Cozy Comfort.

The application connects customers, sellers, distributors and the manufacturer through an ASP.NET Core Web API. It replaces manual communication through emails, phone calls and spreadsheets with an API-based workflow.

## Main Features

- Customer product catalogue
- Shopping cart and checkout
- Seller order management
- Seller inventory management
- Distributor stock requests
- Manufacturer fulfilment requests
- Production lead-time handling
- Workflow notifications
- Role-based dashboard login
- API documentation with Scalar/OpenAPI
- Entity Framework Core database migrations
- Automated service tests

## Screenshots

### Customer Experience

| Home Page | Products Page |
|---|---|
| <img src="Screenshots/Customer%20Home%20Page.png" alt="Customer home page" width="100%"> | <img src="Screenshots/Products%20Page.png" alt="Products page" width="100%"> |

| Cart Page |
|---|
| <img src="Screenshots/Cart%20Page.png" alt="Shopping cart page" width="100%"> |

### Admin Login Pages

| Seller Login | Distributor Login | Manufacturer Login |
|---|---|---|
| <img src="Screenshots/Seller%20Login%20Page.png" alt="Seller login page" width="100%"> | <img src="Screenshots/Distributor%20Login%20Page.png" alt="Distributor login page" width="100%"> | <img src="Screenshots/Manufacturer%20Login%20Page.png" alt="Manufacturer login page" width="100%"> |

### Admin Dashboards

| Seller Dashboard | Distributor Dashboard |
|---|---|
| <img src="Screenshots/Seller%20Dashboard.png" alt="Seller dashboard" width="100%"> | <img src="Screenshots/Distributor%20Dashboard.png" alt="Distributor dashboard" width="100%"> |

| Manufacturer Dashboard |
|---|
| <img src="Screenshots/Manufacturer%20Dashboard.png" alt="Manufacturer dashboard" width="100%"> |

### API Documentation

| Scalar API Documentation |
|---|
| <img src="Screenshots/API.png" alt="Scalar API documentation" width="100%"> |

## System Roles

### Customer

- View blanket products
- Add products to cart
- Place orders
- Receive order updates

### Seller

- View customer orders
- Manage seller inventory
- Request stock from distributor
- View workflow notifications

### Distributor

- View seller stock requests
- Approve or reject requests
- Manage distributor inventory
- Escalate insufficient stock requests to manufacturer

### Manufacturer

- View distributor requests
- Approve requests using factory stock
- Provide production lead times
- Manage manufacturer inventory

## Technology Stack

### Backend

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server Express
- Scalar/OpenAPI
- JSON

### Frontend

- PHP
- HTML
- CSS
- JavaScript

### Testing

- .NET console-based service tests
- API endpoint testing
- Functional workflow testing

## Project Structure

```text
cozy-comfort-soc-system/
├── client/
│   ├── customer-site/
│   ├── seller-admin/
│   ├── distributor-admin/
│   ├── manufacturer-admin/
│   └── shared/
├── database/
├── Screenshots/
├── scripts/
├── src/
│   └── CozyComfort.Api/
├── tests/
│   └── CozyComfort.Tests/
├── CozyComfort.sln
├── .gitignore
└── README.md
```

## Prerequisites

Install the following software:

- .NET SDK 8.0 or newer
- SQL Server Express
- SQL Server Management Studio
- PHP 8 or newer, or WAMP
- Git

## Database Configuration

The project uses SQL Server Express.

Default connection string:

```json
{
  "ConnectionStrings": {
    "CozyComfortDb": "Server=.\\SQLEXPRESS;Database=CozyComfortDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;MultipleActiveResultSets=True"
  }
}
```

Update the connection string in:

```text
src/CozyComfort.Api/appsettings.json
```

when your SQL Server instance uses a different name.

## Apply Database Migration

From the project root:

```powershell
dotnet ef database update --project src/CozyComfort.Api/CozyComfort.Api.csproj --startup-project src/CozyComfort.Api/CozyComfort.Api.csproj --context CozyComfortDbContext
```

## Build the Project

```powershell
dotnet build CozyComfort.sln
```

## Run the API

```powershell
dotnet run --project src/CozyComfort.Api/CozyComfort.Api.csproj --urls http://localhost:5088
```

API documentation:

```text
http://localhost:5088/api/docs
```

OpenAPI JSON:

```text
http://localhost:5088/openapi/v1.json
```

## Run the PHP Client

Open a second terminal:

```powershell
php -S localhost:8080 -t client
```

Customer site:

```text
http://localhost:8080/customer-site/
```

Seller dashboard:

```text
http://localhost:8080/seller-admin/login.php
```

Distributor dashboard:

```text
http://localhost:8080/distributor-admin/login.php
```

Manufacturer dashboard:

```text
http://localhost:8080/manufacturer-admin/login.php
```

## Demo Credentials

These accounts are included only for local demonstration.

| Role | Username | Password |
|---|---|---|
| Seller | `seller` | `seller123` |
| Distributor | `distributor` | `distributor123` |
| Manufacturer | `manufacturer` | `manufacturer123` |

## Run Automated Tests

```powershell
dotnet run --project tests/CozyComfort.Tests/CozyComfort.Tests.csproj
```

## Main Workflow

1. A customer adds a blanket to the cart and places an order.
2. The API checks seller inventory.
3. If seller stock is available, the order is confirmed.
4. If seller stock is insufficient, a distributor request is created.
5. The distributor fulfils the request or escalates it.
6. The manufacturer supplies factory stock or provides a production lead time.
7. Notifications and order statuses are updated automatically.

## API Endpoints

### Authentication

```text
POST /api/auth/login
```

### Products

```text
GET /api/products
GET /api/products/{id}
```

### Inventory

```text
GET /api/inventory
GET /api/inventory?ownerType=Seller
PUT /api/inventory/{ownerType}/{blanketModelId}
```

### Orders

```text
GET /api/orders
GET /api/orders/{id}
POST /api/orders
POST /api/orders/{id}/notify
```

### Service Requests

```text
GET /api/requests
GET /api/requests?role=Distributor
GET /api/requests?role=Distributor&status=Pending
GET /api/requests/{id}
POST /api/requests
POST /api/requests/{id}/approve
POST /api/requests/{id}/reject
```

### Notifications

```text
GET /api/notifications
GET /api/notifications?role=Seller
POST /api/notifications/{id}/read
```

## Architecture

The system follows a service-oriented design using independent API endpoints for:

- Authentication
- Products
- Inventory
- Orders
- Service requests
- Notifications

## Testing Coverage

The project includes testing for:

- Solution build
- Database migration
- API documentation
- OpenAPI JSON
- Product retrieval
- Valid and invalid product IDs
- Seller login
- Distributor login
- Manufacturer login
- Customer product page
- Shopping cart
- Checkout
- Seller stock handling
- Distributor approval
- Manufacturer escalation
- Production lead time
- Automated service tests

## Security Notes

- Demo accounts are intended only for local testing.
- Do not reuse demo passwords for real accounts.
- Do not commit production credentials or private connection strings.
- Use environment variables or local configuration files for sensitive values.

## Author

**Prabath Udayanga**

- GitHub: [Prabath397](https://github.com/Prabath397)
- Portfolio: [prabath397.github.io](https://prabath397.github.io)
