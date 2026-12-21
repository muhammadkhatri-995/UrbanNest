# UrbanNest Realty – Modular Property Enquiry API & Blazor Portal

UrbanNest Realty is a modular monolith real estate management application built with **ASP.NET Core 8 Web API**, **Blazor Web App (Interactive Server)**, **Entity Framework Core**, **PostgreSQL**, **JWT Authentication**, **xUnit**, **Docker Compose**, and **GitHub Actions**.

---

## Architecture

```mermaid
flowchart LR
    User["Admin / Agent Browser"] --> Blazor["UrbanNest.Blazor\n(Blazor Web App :5026)"]
    Blazor -->|"HTTP + JWT Bearer"| API["UrbanNest.API\n(ASP.NET Core 8 Web API :5272)"]
    API -->|"EF Core + Npgsql"| DB[("PostgreSQL 16\n(urbannest)")]

    subgraph API_Modules["Modular Monolith (UrbanNest.API)"]
        Listings["Features/Listings"]
        Enquiries["Features/Enquiries"]
        Identity["Features/Identity"]
        Dashboard["Features/Dashboard"]
    end

    API --- API_Modules
```

### Solution Structure

- `src/UrbanNest.API` — Modular ASP.NET Core 8 Web API (`Listings`, `Enquiries`, `Identity`, `Dashboard`)
- `src/UrbanNest.Blazor` — Blazor Web App portal (`Dashboard`, `Listings`, `Enquiries`, `Users`, `Settings`, `Login`)
- `src/UrbanNest.Tests` — xUnit unit test suite (`68` tests covering Listings, Enquiries, Identity, Permissions, Dashboard)
- `docker-compose.yml` — Starts PostgreSQL, `UrbanNest.API`, and `UrbanNest.Blazor` together
- `.github/workflows/ci.yml` — GitHub Actions CI pipeline (restore, build, test)

---

## Database Evolution (SQLite → PostgreSQL)

- **Task 1 (Initial Listings):** Developed with SQLite for local development.
- **Integrated Application (Modules 2–4):** Upgraded to **PostgreSQL** (`Npgsql.EntityFrameworkCore.PostgreSQL`) with EF Core migrations (`InitialCreate`, `MakeImageUrlNullable`, `AddEnquiries`, `AddIdentityAndEnquiryOwnership`) and automatic development seeding (`40+` generated sample properties, sample enquiries, and sample Admin/Agent accounts).

---

## Role-Based Permission Matrix

| Capability | Admin | Agent |
|---|---|---|
| Access Dashboard & Property Listings | Yes | Yes |
| Submit / Record New Buyer Enquiries (`POST /api/enquiries`) | No | Yes |
| View Enquiries (`GET /api/enquiries`, `GET /api/enquiries/{id}`) | All enquiries | Own recorded enquiries only |
| Update Enquiry Status (`PATCH /api/enquiries/{id}/status`) | Yes | No |
| User Management (`GET/POST /api/users`, `PATCH /api/users/{id}/status`) | Yes | No |
| Change Own Password (`POST /api/auth/change-password`) | Yes | Yes |

---

## API Endpoints

### Identity & Users
- `POST /api/auth/login` — Authenticate and receive JWT token (`AllowAnonymous`)
- `GET /api/auth/me` — Get current authenticated user profile
- `POST /api/auth/change-password` — Update current user's password
- `GET /api/users` — List all users (**Admin only**)
- `POST /api/users` — Create a new Admin or Agent user (**Admin only**)
- `PATCH /api/users/{id}/status` — Activate or deactivate a user (**Admin only**)

### Dashboard & Listings
- `GET /api/dashboard` — KPIs, property type/status breakdown, recent properties & enquiries
- `GET /api/listings?page=1&pageSize=10&city=Karachi&search=...&propertyType=...` — Paginated, filtered listings
- `GET /api/listings/{id}` — Property details
- `GET /api/listings/cities` — Distinct sorted cities

### Enquiries
- `POST /api/enquiries` — Record a buyer enquiry (**Agent only**)
- `GET /api/enquiries?page=1&pageSize=10&status=pending&propertyId=1&search=...` — Paginated enquiries (Admin: all, Agent: own)
- `GET /api/enquiries/{id}` — Enquiry details
- `PATCH /api/enquiries/{id}/status` — Update enquiry status (`pending`, `contracted`, `closed`) (**Admin only**)

---

## Running Locally

### 1. Configure User Secrets (API)

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=urbannest;Username=postgres;Password=YOUR_DB_PASSWORD" --project src/UrbanNest.API/UrbanNest.API.csproj
dotnet user-secrets set "Jwt:Key" "YOUR_32_CHAR_MINIMUM_JWT_SIGNING_KEY" --project src/UrbanNest.API/UrbanNest.API.csproj
dotnet user-secrets set "SeedSettings:AdminPassword" "Admin@12345" --project src/UrbanNest.API/UrbanNest.API.csproj
dotnet user-secrets set "SeedSettings:AgentPassword" "Agent@12345" --project src/UrbanNest.API/UrbanNest.API.csproj
```

### 2. Apply Migrations & Run

```powershell
dotnet ef database update --project src/UrbanNest.API/UrbanNest.API.csproj
dotnet run --project src/UrbanNest.API/UrbanNest.API.csproj --launch-profile http
dotnet run --project src/UrbanNest.Blazor/UrbanNest.Blazor.csproj --launch-profile http
```

- **API Swagger:** `http://localhost:5272/swagger`
- **Blazor Portal:** `http://localhost:5026`
- **Sample Dev Accounts:**
  - Admin: `admin@urbannest.local`
  - Agent: `agent@urbannest.local`

---

## Running with Docker Compose

1. Copy `.env.example` to `.env` and fill in your passwords and `JWT_KEY`:
   ```powershell
   Copy-Item .env.example .env
   ```
2. Start all services (PostgreSQL + API + Blazor):
   ```powershell
   docker compose up --build
   ```
3. Open `http://localhost:5026` for the Blazor Portal and `http://localhost:5272` for the API.

---

## This step

All property and buyer records are generated sample data (no real customer information is used).

### `dotnet run` command

```powershell
dotnet run --project src/UrbanNest.API/UrbanNest.API.csproj --launch-profile http
```

### `curl` example

```bash
curl -s -X POST http://localhost:5272/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@urbannest.local","password":"Admin@12345"}'

curl -s -H "Authorization: Bearer <TOKEN>" \
  "http://localhost:5272/api/listings?page=1&pageSize=2&city=Karachi"
```

### Actual API JSON response

```json
{"items":[{"id":41,"title":"Penthouse in Clifton Block 8","description":"Duplex penthouse with a private terrace, a jacuzzi and a panoramic view of the city.","city":"Karachi","address":"Block 8, Clifton","price":95000000.00,"bedrooms":4,"bathrooms":4,"areaSqFt":3200,"propertyType":"Apartment","status":"Available","imageUrl":"https://picsum.photos/seed/urbannest41/800/600","createdAt":"2026-12-14T16:14:33.86826Z"},{"id":1,"title":"Modern 3 Bed Apartment in Clifton","description":"Sea-facing apartment with a spacious lounge, modular kitchen, covered parking and 24/7 security. Walking distance to Clifton Beach.","city":"Karachi","address":"Block 5, Clifton","price":28500000.00,"bedrooms":3,"bathrooms":3,"areaSqFt":1850,"propertyType":"Apartment","status":"Available","imageUrl":"https://picsum.photos/seed/urbannest1/800/600","createdAt":"2026-12-13T16:14:33.86826Z"}],"page":1,"pageSize":2,"totalCount":8,"totalPages":4,"hasPreviousPage":false,"hasNextPage":true}
```

### Test Output (`dotnet test`)

```text
Test Run Successful.
Total tests: 68
     Passed: 68
 Total time: 6.8038 Seconds
```
