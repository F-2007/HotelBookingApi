# 🏨 Hotel Reservation System — Backend API (`HotelBookingApi`)

A robust, enterprise-ready **ASP.NET Core 9 Web API** for managing hotel bookings, room inventory, search availability, user authentication, and admin operational workflows.

---

## 📌 1. Project Overview & MVP Scope

The **Hotel Reservation System Backend** provides the business logic, security enforcement, data persistence, and REST endpoints for both customer-facing hotel booking applications and administrative management dashboards.

### Key Capabilities
- 🔐 **Authentication & Authorization**: Secure JWT-based authentication with Role-Based Access Control (`User` and `Admin`).
- 🏨 **Hotel & Room Management**: Admin CRUD for hotels, room types, capacities, prices, and room inventory.
- 🔍 **Search & Availability**: Public hotel search by city and daily inventory availability tracking per room type.
- 📅 **Reservation Management**: User booking requests, status lifecycle tracking (`Pending` $\rightarrow$ `Confirmed` / `Rejected` / `Cancelled`), and automated stay night calculation.
- 🛡️ **Double-Booking Prevention**: Transactional inventory checking and reservation locking to guarantee availability integrity.

---

## 🛠️ 2. Tech Stack

| Layer | Technology |
|---|---|
| **Framework** | ASP.NET Core 9 Web API |
| **Language** | C# 13 / .NET 9 |
| **Database** | SQL Server |
| **ORM** | Entity Framework Core 9 |
| **Security / Auth** | System.IdentityModel.Tokens.Jwt + BCrypt.Net-Next (Password Hashing) |
| **API Documentation** | Swagger / OpenAPI UI (Swashbuckle) |
| **Testing** | xUnit, Moq, EF Core In-Memory |

---

## 📁 3. Project Architecture & Folder Structure

The project follows a clean 3-tier architecture: **Controllers (Presentation)** $\rightarrow$ **Services (Business Logic)** $\rightarrow$ **DbContext / Data (Persistence)**.

```
HotelBookingApi/
├── Controllers/                # REST Controllers exposing HTTP endpoints
│   ├── AdminBookingsController.cs  # Admin reservation approval/rejection logic
│   ├── AuthController.cs           # User registration and login endpoints
│   ├── BookingsController.cs       # User reservation creation, listing, & cancellation
│   ├── HotelsController.cs         # Public hotel search & Admin hotel CRUD
│   ├── RoomInventoryController.cs  # Availability lookups & Admin stock updates
│   └── RoomTypesController.cs      # Admin room type management
├── Services/                   # Core Domain Logic Services
│   ├── AuthService.cs / IAuthService.cs
│   └── BookingService.cs / IBookingService.cs
├── Models/                     # Entity Data Models
│   ├── User.cs
│   ├── Hotel.cs
│   ├── RoomType.cs
│   ├── RoomInventory.cs
│   ├── Booking.cs
│   └── Enums/
│       ├── UserRole.cs        # User, Admin
│       └── BookingStatus.cs   # Pending, Confirmed, Rejected, Cancelled, Completed
├── DTOs/                       # Data Transfer Objects for requests and responses
│   ├── Auth/
│   ├── Bookings/
│   ├── Hotels/
│   ├── RoomInventory/
│   └── RoomTypes/
├── Data/                       # Entity Framework Core Database Context
│   ├── AppDbContext.cs
│   └── SeedData.cs            # Automatic admin seeding on application launch
├── Middleware/                 # Custom ASP.NET Core Middleware
│   └── ExceptionHandlingMiddleware.cs # Global exception to HTTP status code mapping
├── Migrations/                 # EF Core Code-First Database Migrations
├── Program.cs                  # Application bootstrap, DI container, & pipeline configuration
├── appsettings.json            # Configuration settings (Connection Strings, JWT keys)
└── HotelBookingApi.csproj      # Project dependencies and configuration
```

---

## 🚀 4. Local Setup & Installation Guide

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download) or higher
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (LocalDB, Express, or Full Server)
- [EF Core Global Tool](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) (Installed via `dotnet tool install --global dotnet-ef`)

### Step 1: Clone & Navigate to Project
```bash
git clone <repository-url>
cd HotelBookingApi
```

### Step 2: Configure Database Connection & JWT Settings
Open `appsettings.json` and configure your SQL Server connection string and JWT secret key:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HotelBookingDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "SuperSecretKeyForHotelBookingApi2026!MustBeVeryLong",
    "Issuer": "HotelBookingApi",
    "Audience": "HotelBookingUsers"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Step 3: Run Database Migrations
Apply database migrations to create the database and tables in SQL Server:

```bash
dotnet ef database update
```
*(Note: `Program.cs` automatically executes `context.Database.Migrate()` and `SeedData.Seed(context)` on startup, so migrations will auto-apply when you run the project).*

### Step 4: Run the Application
```bash
dotnet run
```
The server will start at:
- **HTTP**: `http://localhost:5086`
- **Swagger UI**: `http://localhost:5086/swagger`

---

## 🔑 5. Default Seed Data

On initial startup, the backend automatically seeds default initial data if none exists:

| Resource | Credentials / Data | Role / Details |
|---|---|---|
| **Admin Account** | Email: `admin@hotel.com`<br>Password: `Admin123!` | Role: `Admin` |
| **Sample Hotel** | Name: `Sunshine Grand Hotel`<br>City: `Cairo` | 4-Star Hotel |
| **Sample Room Type** | Name: `Deluxe Double`<br>Price: `$120/night` | Belongs to `Sunshine Grand Hotel` |

---

## 🔐 6. Authentication & Authorization Workflow

The API uses **JSON Web Tokens (JWT)** for stateless authentication.

1. **Register/Login**: Send `POST /api/auth/login` with your credentials.
2. **Token Extraction**: Receive response containing `"token": "eyJhbGci..."`.
3. **Authorization Header**: Attach token to protected HTTP requests:
   ```http
   Authorization: Bearer <YOUR_JWT_TOKEN>
   ```
4. **Role Enforcement**:
   - `User`: Access to search hotels, view room availability, create bookings, view personal bookings, cancel personal bookings.
   - `Admin`: Access to create/edit/delete hotels, manage room types, set room daily inventory, view all system bookings, confirm/reject bookings.

---

## 📡 7. API Reference Matrix

### Authentication Endpoints (`/api/auth`)
| Method | Endpoint | Auth Required | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | Public | Register a new customer user account |
| `POST` | `/api/auth/login` | Public | Authenticate user and receive JWT token |

### Hotel Endpoints (`/api/hotels`)
| Method | Endpoint | Auth Required | Description |
|---|---|---|---|
| `GET` | `/api/hotels` | Public | Search/list all hotels (optional filter: `?city=Cairo`) |
| `GET` | `/api/hotels/{id}` | Public | Get single hotel details including room types |
| `POST` | `/api/admin/hotels` | `Admin` | Create a new hotel |
| `PUT` | `/api/admin/hotels/{id}` | `Admin` | Update an existing hotel |
| `DELETE` | `/api/admin/hotels/{id}` | `Admin` | Delete a hotel and associated room types |

### Room Type Endpoints (`/api/admin`)
| Method | Endpoint | Auth Required | Description |
|---|---|---|---|
| `POST` | `/api/admin/hotels/{hotelId}/room-types` | `Admin` | Create a room type for a hotel |
| `PUT` | `/api/admin/room-types/{id}` | `Admin` | Update room type capacity, bed type, or price |
| `DELETE` | `/api/admin/room-types/{id}` | `Admin` | Delete a room type |

### Inventory & Availability Endpoints
| Method | Endpoint | Auth Required | Description |
|---|---|---|---|
| `GET` | `/api/room-types/{id}/availability` | Public | Get available room counts between dates (`?from=YYYY-MM-DD&to=YYYY-MM-DD`) |
| `PUT` | `/api/admin/room-inventory` | `Admin` | Set total room inventory count for a specific date |

### Booking Endpoints (Customer & Admin)
| Method | Endpoint | Auth Required | Description |
|---|---|---|---|
| `POST` | `/api/bookings` | `User`/`Admin` | Submit a booking request (Status: `Pending`) |
| `GET` | `/api/me/bookings` | `User`/`Admin` | Retrieve logged-in user's bookings |
| `PATCH` | `/api/bookings/{id}/cancel` | `User`/`Admin` | Cancel a confirmed booking (Restores inventory) |
| `GET` | `/api/admin/bookings` | `Admin` | Retrieve all bookings (optional filter: `?status=Pending`) |
| `PATCH` | `/api/admin/bookings/{id}/confirm` | `Admin` | Confirm a pending booking (Decrements inventory) |
| `PATCH` | `/api/admin/bookings/{id}/reject` | `Admin` | Reject a pending booking |

---

## 📝 8. Endpoint Request & Response Examples

### 1. Register User (`POST /api/auth/register`)
**Request Body:**
```json
{
  "name": "Jane Doe",
  "email": "jane@example.com",
  "password": "Password123!"
}
```
**Response (200 OK):**
```json
{
  "userId": 2,
  "name": "Jane Doe",
  "email": "jane@example.com",
  "role": "User",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

### 2. Search Hotels (`GET /api/hotels?city=Cairo`)
**Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "Sunshine Grand Hotel",
    "city": "Cairo",
    "address": "123 Nile St, Cairo",
    "description": "A comfortable stay in the heart of Cairo.",
    "stars": 4,
    "thumbnailUrl": null,
    "createdAt": "2026-08-19T14:00:00Z",
    "roomTypes": [
      {
        "id": 1,
        "hotelId": 1,
        "name": "Deluxe Double",
        "capacity": 2,
        "bedType": "King",
        "basePrice": 120.00,
        "description": "Spacious room with city view."
      }
    ]
  }
]
```

---

### 3. Set Room Daily Inventory (`PUT /api/admin/room-inventory`)
**Headers:** `Authorization: Bearer <ADMIN_JWT_TOKEN>`
**Request Body:**
```json
{
  "roomTypeId": 1,
  "date": "2026-08-20",
  "totalRooms": 5
}
```
**Response (200 OK):**
```json
{
  "date": "2026-08-20",
  "totalRooms": 5,
  "soldRooms": 0,
  "availableRooms": 5
}
```

---

### 4. Create Booking Request (`POST /api/bookings`)
**Headers:** `Authorization: Bearer <USER_JWT_TOKEN>`
**Request Body:**
```json
{
  "hotelId": 1,
  "roomTypeId": 1,
  "checkIn": "2026-08-20",
  "checkOut": "2026-08-22"
}
```
**Response (200 OK):**
```json
{
  "id": 1,
  "userId": 2,
  "userName": "Jane Doe",
  "hotelId": 1,
  "hotelName": "Sunshine Grand Hotel",
  "roomTypeId": 1,
  "roomTypeName": "Deluxe Double",
  "checkIn": "2026-08-20",
  "checkOut": "2026-08-22",
  "nights": 2,
  "totalPrice": 240.00,
  "status": "Pending",
  "createdAt": "2026-08-19T14:30:00Z"
}
```

---

### 5. Admin Confirm Booking (`PATCH /api/admin/bookings/1/confirm`)
**Headers:** `Authorization: Bearer <ADMIN_JWT_TOKEN>`
**Response (200 OK):**
```json
{
  "id": 1,
  "status": "Confirmed",
  "totalPrice": 240.00,
  "nights": 2
}
```

---

## ⚡ 9. Global Error Handling & HTTP Status Codes

The API utilizes `ExceptionHandlingMiddleware.cs` to intercept runtime exceptions and return standard JSON error responses:

```json
{
  "error": "No rooms available for 2026-08-20."
}
```

| HTTP Status Code | Meaning | Example Trigger |
|---|---|---|
| `200 OK` | Success | Request succeeded |
| `201 Created` | Created | Resource successfully created |
| `204 No Content` | Deleted | Resource deleted |
| `400 Bad Request` | Validation Failure | Check-in date in past or invalid date range |
| `401 Unauthorized` | Unauthenticated | Missing or expired JWT token |
| `403 Forbidden` | Access Denied | User trying to access Admin endpoints |
| `404 Not Found` | Not Found | Requested Hotel or Booking ID does not exist |
| `500 Server Error` | Unexpected Failure | Unhandled database or system exception |

---

## 🧪 10. Executing Automated Tests

To execute the automated unit and integration tests:

```bash
dotnet test
```

For testing directly with REST clients or VS Code HTTP extension, execute requests inside `HotelBookingApi.http`.
