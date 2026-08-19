# 📘 Hotel Reservation System — Teammate Learning & Concept Guide

Welcome to the **Hotel Reservation System Technical Guide**! 

This document was created specifically for team members who understand basic programming concepts (such as variables, functions, conditional logic, and simple objects) but want to understand how our modern **C# ASP.NET Core Web API** and **SQL Database** work together under the hood.

---

## 🧭 Table of Contents
1. [Core Web & API Concepts](#1-core-web--api-concepts)
2. [C# & ASP.NET Core Building Blocks](#2-c--aspnet-core-building-blocks)
3. [Models vs. DTOs — Why Separate Them?](#3-models-vs-dtos--why-separate-them)
4. [Entity Framework Core & LINQ Explained](#4-entity-framework-core--linq-explained)
5. [Dependency Injection (DI) Simplified](#5-dependency-injection-di-simplified)
6. [Async & Await — How APIs Handle Multiple Requests](#6-async--await--how-apis-handle-multiple-requests)
7. [JWT Authentication & Role Enforcement](#7-jwt-authentication--role-enforcement)
8. [Database Transactions & Double-Booking Prevention](#8-database-transactions--double-booking-prevention)
9. [End-to-End Request Journey (Step-by-Step Trace)](#9-end-to-end-request-journey-step-by-step-trace)
10. [Booking Status Lifecycle State Machine](#10-booking-status-lifecycle-state-machine)

---

## 1. Core Web & API Concepts

### Client-Server Architecture
Our project is split into two independent parts:
1. **Frontend (Client)**: HTML/CSS/JavaScript running in the user's browser.
2. **Backend (Server API)**: C# ASP.NET Core running on our server, connected to SQL Server.

They communicate using **HTTP Requests** and **JSON Data**.

```
+------------------+                    HTTP Request (JSON)                  +----------------------+
|                  | ------------------------------------------------------> |                      |
|  Browser / UI    |                                                         | ASP.NET Core Web API |
| (JavaScript/HTML)| <------------------------------------------------------ |     (C# Backend)     |
+------------------+                    HTTP Response (JSON)                 +----------------------+
                                                                                        |
                                                                                        | SQL Queries
                                                                                        v
                                                                             +----------------------+
                                                                             | SQL Server Database  |
                                                                             +----------------------+
```

### Common HTTP Verbs
- `GET`: Fetch data from the server (e.g., Search hotels). **Never modifies data**.
- `POST`: Create new data (e.g., Register user, submit booking).
- `PUT`: Replace or set complete records (e.g., Set daily room inventory).
- `PATCH`: Update part of a record (e.g., Admin confirm booking status).
- `DELETE`: Remove data (e.g., Delete hotel).

---

## 2. C# & ASP.NET Core Building Blocks

Our backend project contains specific folders, each with a single responsibility:

| Component | Directory | What It Does | Analogy |
|---|---|---|---|
| **Controllers** | `/Controllers` | Handles HTTP requests, checks authorization, calls services, returns HTTP status codes | **Restaurant Waiter**: Takes your order, gives it to kitchen, brings food back |
| **Services** | `/Services` | Contains the actual business math, availability rules, and transaction checks | **Head Chef**: Executes the complex recipe logic |
| **Entities / Models** | `/Models` | C# classes representing SQL database tables | **Database Blueprint**: Map of stored tables |
| **DTOs** | `/DTOs` | Lightweight C# classes used for network payload transfer | **Order Ticket**: Exact information passed between customer and kitchen |
| **DbContext** | `/Data` | Interface between C# code and the SQL Server database | **Database Manager**: Executes queries and updates |
| **Middleware** | `/Middleware` | Code that inspects or alters requests before they reach controllers | **Security Guard**: Inspects incoming tickets and handles crashes |

---

## 3. Models vs. DTOs — Why Separate Them?

You might wonder: *If we already have a `Booking` model, why create `CreateBookingDto` and `BookingResponseDto`?*

### The Risk of Exposing Raw Entities (`Models`)
A raw Entity model matches the database structure directly:
```csharp
// Models/Booking.cs
public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }  // Full database entity relation
    public BookingStatus Status { get; set; }
    public decimal TotalPrice { get; set; }
    // ...
}
```

If we accept a raw `Booking` object directly in our HTTP POST request:
1. **Security Vulnerability (Over-posting)**: A malicious user could send `"Status": "Confirmed"` in the JSON request body and confirm their own booking without admin approval!
2. **Circular Reference Crash**: Serializing `User` inside `Booking` inside `User` creates an infinite JSON loop.

### The Solution: DTOs (Data Transfer Objects)
DTOs isolate external network payloads from internal database structure.

- **`CreateBookingDto` (Input)**: Only fields the client is allowed to send.
  ```csharp
  public class CreateBookingDto
  {
      public int HotelId { get; set; }
      public int RoomTypeId { get; set; }
      public DateOnly CheckIn { get; set; }
      public DateOnly CheckOut { get; set; }
  }
  ```
- **`BookingResponseDto` (Output)**: Clean, safe JSON response sent back to client.

---

## 4. Entity Framework Core & LINQ Explained

Instead of writing raw SQL strings like `SELECT * FROM Hotels WHERE City = 'Cairo'`, we use **Entity Framework Core (EF Core)** and **LINQ** (Language Integrated Query).

### LINQ to SQL Translation Example
When you write this C# code in `HotelsController.cs`:

```csharp
var hotels = await _context.Hotels
    .Where(h => h.City.ToLower() == "cairo")
    .ToListAsync();
```

EF Core automatically translates it to SQL:
```sql
SELECT [h].[Id], [h].[Name], [h].[City], [h].[Address], [h].[Stars]
FROM [Hotels] AS [h]
WHERE LOWER([h].[City]) = N'cairo';
```

### Key EF Core Operations
- `_context.Hotels.Add(hotel);`: Marks `hotel` object to be inserted.
- `await _context.SaveChangesAsync();`: Executes SQL `INSERT`/`UPDATE`/`DELETE` queries inside a database commit.
- `.Include(h => h.RoomTypes)`: Performs a SQL `LEFT JOIN` to load related room types in one query.

---

## 5. Dependency Injection (DI) Simplified

In traditional C# code, if class `A` needs class `B`, it creates it directly:
```csharp
// ❌ Hard-coded dependency (Hard to test or modify)
var service = new BookingService(new AppDbContext());
```

In ASP.NET Core, we use **Dependency Injection (DI)**. In `Program.cs`, we register services with the system container:

```csharp
// Program.cs
builder.Services.AddScoped<IBookingService, BookingService>();
```

Then in `BookingsController.cs`, ASP.NET Core automatically supplies the service through the constructor:

```csharp
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    // ASP.NET Core injects BookingService automatically here!
    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }
}
```

### Why is DI Great?
1. **Loose Coupling**: Controllers don't care *how* `BookingService` works, only that it satisfies `IBookingService`.
2. **Easy Testing**: We can easily pass a fake or mock service during unit tests.

---

## 6. Async & Await — How APIs Handle Multiple Requests

Web servers handle thousands of concurrent users. In traditional synchronous code, when a database query takes 100 milliseconds, the server thread freezes and waits idle.

With `async` and `await`, the server thread is freed to handle other incoming user requests while waiting for SQL Server to respond:

```csharp
// 'async' tells C# this method performs background asynchronous work
public async Task<ActionResult<List<Hotel>>> GetHotels()
{
    // 'await' pauses this method without blocking the CPU thread
    var hotels = await _context.Hotels.ToListAsync();
    
    return Ok(hotels);
}
```

---

## 7. JWT Authentication & Role Enforcement

### What is a JWT (JSON Web Token)?
When a user logs in via `POST /api/auth/login`, the backend generates a signed token string containing encoded information (claims) such as User ID, Email, and Role (`User` or `Admin`).

```
Header (Algorithm)  .  Payload (Claims & User Info)  .  Signature (Secret Key)
eyJhbGciOiJIUzI1...  .  eyJzdWIiOiIxMjM0NTY3OD...  .  w48XN6vTz5F7K9...
```

### Protecting API Endpoints
We add attributes above controller actions to restrict access:

```csharp
// 1. Any authenticated logged-in user can access this endpoint
[Authorize]
[HttpPost("/api/bookings")]
public async Task<IActionResult> CreateBooking(...) { ... }

// 2. Only users with Role = "Admin" can access this endpoint
[Authorize(Roles = "Admin")]
[HttpPut("/api/admin/room-inventory")]
public async Task<IActionResult> SetInventory(...) { ... }
```

If a regular user tries to call an Admin endpoint, ASP.NET Core automatically returns `403 Forbidden` without even executing the action code.

---

## 8. Database Transactions & Double-Booking Prevention

One of the most critical challenges in hotel booking systems is preventing **double booking** (two guests booking the last available room at the exact same second).

In `BookingService.cs`, we use an explicit **Database Transaction**:

```csharp
public async Task<BookingResponseDto> ConfirmBooking(int bookingId)
{
    // 1. Start Database Transaction
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        // 2. Check room inventory for each night of stay
        for (var date = booking.CheckIn; date < booking.CheckOut; date = date.AddDays(1))
        {
            var inventory = await _context.RoomInventories
                .FirstOrDefaultAsync(ri => ri.RoomTypeId == booking.RoomTypeId && ri.Date == date);

            if (inventory == null || inventory.AvailableRooms <= 0)
            {
                // NO ROOM LEFT! Cancel everything done so far in this transaction
                await transaction.RollbackAsync();
                throw new InvalidOperationException($"No rooms available for {date}.");
            }

            // 3. Decrement availability
            inventory.BookedRooms++;
        }

        // 4. Update status to Confirmed
        booking.Status = BookingStatus.Confirmed;
        await _context.SaveChangesAsync();

        // 5. Save permanently
        await transaction.CommitAsync();
        return MapToDto(booking);
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
}
```

### Why use a Transaction (`BeginTransactionAsync`)?
If a user tries to book a 3-night stay, but night #3 is sold out:
Without a transaction, nights #1 and #2 would be deducted, leaving the database corrupted!
With a transaction (`RollbackAsync`), all changes across all 3 nights are completely undone if any single step fails.

---

## 9. End-to-End Request Journey (Step-by-Step Trace)

Here is exactly what happens when a user clicks **"Book Now"** on the Frontend:

```
[ User clicks "Book Now" ]
           |
           v
1. JavaScript sends HTTP POST to http://localhost:5086/api/bookings
   Header: Authorization: Bearer eyJhbGci... (User JWT)
   Body: { "hotelId": 1, "roomTypeId": 1, "checkIn": "2026-08-20", "checkOut": "2026-08-22" }
           |
           v
2. ExceptionHandlingMiddleware intercepts request (Ready to catch any unexpected errors)
           |
           v
3. ASP.NET Core Authentication validates JWT token signature and extracts CurrentUserId
           |
           v
4. BookingsController.CreateBooking() receives CreateBookingDto
           |
           v
5. BookingService.CreateBooking() validates business rules:
   - Check-in before Check-out? (Yes)
   - Check-in date not in past? (Yes)
   - Rooms available in RoomInventory table for all dates? (Yes)
           |
           v
6. Booking record added to AppDbContext with Status = BookingStatus.Pending
   - Calculated Nights = 2
   - Calculated TotalPrice = 2 * $120 = $240
           |
           v
7. _context.SaveChangesAsync() executes SQL INSERT command into SQL Server Bookings table
           |
           v
8. BookingResponseDto mapped and returned as HTTP 200 OK JSON response
           |
           v
9. Frontend receives JSON and displays "Booking Request Submitted! Status: PENDING"
```

---

## 10. Booking Status Lifecycle State Machine

A reservation moves through strict status transitions:

```
                  +-------------------+
                  |  User Submits     |
                  |  Booking Request  |
                  +-------------------+
                            |
                            v
                  +-------------------+
                  |      PENDING      |
                  +-------------------+
                   /                 \
     Admin Confirms                   Admin Rejects
                 /                     \
                v                       v
      +-------------------+   +-------------------+
      |     CONFIRMED     |   |     REJECTED      |
      +-------------------+   +-------------------+
        /               \
User Cancels         Stay Completed
      /                   \
     v                     v
+-----------+       +-----------+
| CANCELLED |       | COMPLETED |
+-----------+       +-----------+
```

### Transition Rules:
1. Initial status is always **`Pending`**. (Inventory is **NOT** decremented yet).
2. Admin can change **`Pending`** $\rightarrow$ **`Confirmed`** (Inventory decremented by 1 per night).
3. Admin can change **`Pending`** $\rightarrow$ **`Rejected`** (No inventory change).
4. User can change **`Confirmed`** $\rightarrow$ **`Cancelled`** (Inventory restored by 1 per night).
5. No direct state jumps allowed (e.g., Cannot cancel a Rejected booking).
