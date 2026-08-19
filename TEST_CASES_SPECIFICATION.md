# 🧪 Complete Test Cases Specification — Hotel Reservation System

This document contains the complete test scenario matrix covering all **Backend API Endpoints**, **Business Logic Services**, **Database Constraints**, **Edge Cases**, and **Frontend User Workflows** for the Hotel Reservation System.

---

## 📊 Summary of Test Coverage

| Category | Modules Covered | Total Scenarios |
|---|---|---|
| **1. Authentication & Security** | User Registration, Login, JWT Tokens, Roles | 8 Scenarios |
| **2. Hotels & Room Types** | Public Search, Admin CRUD, Role Authorization | 10 Scenarios |
| **3. Inventory & Availability** | Daily Stock Management, Availability Queries | 6 Scenarios |
| **4. Customer Reservations** | Booking Request, Date Validations, My Bookings, Cancellation | 12 Scenarios |
| **5. Admin Reservation Management**| List Bookings, Status Filter, Confirmation, Rejection | 8 Scenarios |
| **6. Concurrency & Transactions** | Double-Booking Prevention, Transaction Rollback | 4 Scenarios |
| **7. Frontend User Workflows** | Search UI, Details UI, Login/Register UI, Admin Dashboard | 12 Scenarios |
| **Total Test Scenarios** | | **60 Test Cases** |

---

## 🔐 Module 1: Authentication & Security (`/api/auth`)

| Test ID | Scenario Name | Test Steps & Input Data | Expected Result | HTTP Code |
|---|---|---|---|---|
| **TC-AUTH-01** | Successful User Registration | `POST /api/auth/register`<br>Body: `{ "name": "Alice", "email": "alice@test.com", "password": "Password123!" }` | User created with role `User`, returns valid JWT token and `UserId`. | `200 OK` |
| **TC-AUTH-02** | Duplicate Email Registration | `POST /api/auth/register`<br>Body: Email `alice@test.com` (already registered) | Registration fails with error: `"Email is already registered."` | `400 Bad Request` |
| **TC-AUTH-03** | Registration Validation Failure | `POST /api/auth/register`<br>Body: Missing required `password` or invalid email format | Request fails input validation. | `400 Bad Request` |
| **TC-AUTH-04** | Successful User Login | `POST /api/auth/login`<br>Body: `{ "email": "alice@test.com", "password": "Password123!" }` | Authentication succeeds, returns JWT token with claims `UserId`, `Role`. | `200 OK` |
| **TC-AUTH-05** | Admin Login | `POST /api/auth/login`<br>Body: `{ "email": "admin@hotel.com", "password": "Admin123!" }` | Login succeeds, JWT token contains `Role: "Admin"`. | `200 OK` |
| **TC-AUTH-06** | Invalid Password Login | `POST /api/auth/login`<br>Body: Incorrect password for existing email | Login rejected: `"Invalid email or password."` | `400 Bad Request` |
| **TC-AUTH-07** | Non-Existent Email Login | `POST /api/auth/login`<br>Body: Email `unknown@test.com` | Login rejected: `"Invalid email or password."` | `400 Bad Request` |
| **TC-AUTH-08** | Access Protected Endpoint Without Token | `GET /api/me/bookings`<br>Header: No `Authorization` header | Request rejected by authentication middleware. | `401 Unauthorized` |

---

## 🏨 Module 2: Hotels & Room Types (`/api/hotels`, `/api/admin/hotels`, `/api/admin/room-types`)

| Test ID | Scenario Name | Test Steps & Input Data | Expected Result | HTTP Code |
|---|---|---|---|---|
| **TC-HOTEL-01** | Get All Hotels (Public) | `GET /api/hotels` | Returns array of all hotels including nested `RoomTypes`. | `200 OK` |
| **TC-HOTEL-02** | Search Hotels by City | `GET /api/hotels?city=Cairo` | Returns only hotels located in Cairo (case-insensitive search). | `200 OK` |
| **TC-HOTEL-03** | Search Hotels No Results | `GET /api/hotels?city=NonExistentCity` | Returns empty JSON array `[]`. | `200 OK` |
| **TC-HOTEL-04** | Get Hotel By Valid ID | `GET /api/hotels/1` | Returns hotel object with matching ID and associated room types. | `200 OK` |
| **TC-HOTEL-05** | Get Hotel By Invalid ID | `GET /api/hotels/999` | Returns `404 Not Found`. | `404 Not Found` |
| **TC-HOTEL-06** | Admin Create Hotel Success | `POST /api/admin/hotels`<br>Header: Admin Token<br>Body: `{ "name": "Pyramids View", "city": "Giza", "stars": 5 }` | Hotel created in database, returns `201 Created` with new `id`. | `201 Created` |
| **TC-HOTEL-07** | Regular User Create Hotel (Forbidden) | `POST /api/admin/hotels`<br>Header: Customer User Token | Blocked by role authorization middleware. | `403 Forbidden` |
| **TC-HOTEL-08** | Admin Update Hotel | `PUT /api/admin/hotels/1`<br>Header: Admin Token<br>Body: `{ "stars": 5 }` | Hotel updated in database, returns updated hotel object. | `200 OK` |
| **TC-HOTEL-09** | Admin Delete Hotel | `DELETE /api/admin/hotels/1`<br>Header: Admin Token | Hotel and associated room types removed from DB. Returns no content. | `204 No Content` |
| **TC-HOTEL-10** | Admin Add Room Type to Hotel | `POST /api/admin/hotels/1/room-types`<br>Header: Admin Token<br>Body: `{ "name": "Executive Suite", "capacity": 2, "basePrice": 250 }` | Room type created and linked to `HotelId = 1`. | `200 OK` |

---

## 📊 Module 3: Inventory & Availability (`/api/room-inventory`, `/api/room-types/{id}/availability`)

| Test ID | Scenario Name | Test Steps & Input Data | Expected Result | HTTP Code |
|---|---|---|---|---|
| **TC-INV-01** | Admin Set Daily Room Inventory | `PUT /api/admin/room-inventory`<br>Header: Admin Token<br>Body: `{ "roomTypeId": 1, "date": "2026-08-20", "totalRooms": 10 }` | Sets total rooms to 10 for date `2026-08-20`. `SoldRooms` defaults to 0. | `200 OK` |
| **TC-INV-02** | Public Check Availability Date Range | `GET /api/room-types/1/availability?from=2026-08-20&to=2026-08-23` | Returns array of 3 objects representing each date with `totalRooms`, `soldRooms`, `availableRooms`. | `200 OK` |
| **TC-INV-03** | Invalid Date Range Query | `GET /api/room-types/1/availability?from=2026-08-25&to=2026-08-20` | `from` date after `to` date. Fails with error: `` `from` must be earlier than `to`. `` | `400 Bad Request` |
| **TC-INV-04** | Admin Update Existing Inventory Count | `PUT /api/admin/room-inventory`<br>Header: Admin Token<br>Body: Update `totalRooms` from 10 to 15 for existing date | Updates `totalRooms` to 15 without altering existing `soldRooms`. | `200 OK` |
| **TC-INV-05** | Set Inventory Non-Existent Room Type | `PUT /api/admin/room-inventory`<br>Header: Admin Token<br>Body: `roomTypeId: 9999` | Fails with `"Room type not found."` | `404 Not Found` |
| **TC-INV-06** | Availability Calculation Check | Query availability after 2 confirmed bookings | `availableRooms` equals `totalRooms - soldRooms`. | `200 OK` |

---

## 📅 Module 4: Customer Reservations (`/api/bookings`, `/api/me/bookings`)

| Test ID | Scenario Name | Test Steps & Input Data | Expected Result | HTTP Code |
|---|---|---|---|---|
| **TC-BOOK-01**| Create Booking Success (Pending) | `POST /api/bookings`<br>Header: User Token<br>Body: CheckIn: `2026-08-20`, CheckOut: `2026-08-22` (2 nights) | Booking created with `Status = Pending`. `TotalPrice` calculated as `2 * basePrice`. | `200 OK` |
| **TC-BOOK-02**| Check-In Equal To Check-Out | `POST /api/bookings`<br>Body: CheckIn: `2026-08-20`, CheckOut: `2026-08-20` | Fails: `"Check-in must be before check-out."` | `400 Bad Request` |
| **TC-BOOK-03**| Check-In After Check-Out | `POST /api/bookings`<br>Body: CheckIn: `2026-08-22`, CheckOut: `2026-08-20` | Fails: `"Check-in must be before check-out."` | `400 Bad Request` |
| **TC-BOOK-04**| Check-In Date In Past | `POST /api/bookings`<br>Body: CheckIn: `2020-01-01`, CheckOut: `2020-01-05` | Fails: `"Check-in date cannot be in the past."` | `400 Bad Request` |
| **TC-BOOK-05**| Booking No Inventory Set | `POST /api/bookings`<br>Body: CheckIn date with no inventory records | Fails: `"No rooms available for 2026-08-20."` | `400 Bad Request` |
| **TC-BOOK-06**| Booking Sold-Out Inventory | `POST /api/bookings`<br>Body: CheckIn date where `availableRooms <= 0` | Fails: `"No rooms available for 2026-08-20."` | `400 Bad Request` |
| **TC-BOOK-07**| Mismatched Hotel & Room Type | `POST /api/bookings`<br>Body: `hotelId: 1`, `roomTypeId` belonging to Hotel 2 | Fails: `"Room type not found or doesn't belong to this hotel."` | `400 Bad Request` |
| **TC-BOOK-08**| View My Bookings | `GET /api/me/bookings`<br>Header: User Token | Returns array of bookings submitted by logged-in user. | `200 OK` |
| **TC-BOOK-09**| User Cancel Confirmed Booking | `PATCH /api/bookings/1/cancel`<br>Header: User Token | Booking status updated to `Cancelled`. Room inventory restored (`soldRooms` decremented). | `200 OK` |
| **TC-BOOK-10**| User Cancel Pending Booking | `PATCH /api/bookings/1/cancel`<br>Header: User Token | Fails: `"Only confirmed bookings can be cancelled."` | `400 Bad Request` |
| **TC-BOOK-11**| Cancel Other User's Booking | `PATCH /api/bookings/1/cancel`<br>Header: User 2 Token (Booking belongs to User 1) | Rejection: `"You can only cancel your own bookings."` | `403 Forbidden` |
| **TC-BOOK-12**| Cancel Non-Existent Booking | `PATCH /api/bookings/999/cancel`<br>Header: User Token | Fails: `"Booking not found."` | `400 Bad Request` |

---

## 🛠️ Module 5: Admin Reservation Workflow (`/api/admin/bookings`)

| Test ID | Scenario Name | Test Steps & Input Data | Expected Result | HTTP Code |
|---|---|---|---|---|
| **TC-ADM-01** | Get All System Bookings | `GET /api/admin/bookings`<br>Header: Admin Token | Returns list of all customer bookings in the system. | `200 OK` |
| **TC-ADM-02** | Filter Bookings by Status | `GET /api/admin/bookings?status=Pending`<br>Header: Admin Token | Returns only bookings with `Status = Pending`. | `200 OK` |
| **TC-ADM-03** | Admin Confirm Pending Booking | `PATCH /api/admin/bookings/1/confirm`<br>Header: Admin Token | Status changes to `Confirmed`. `BookedRooms` incremented for each night in transaction. | `200 OK` |
| **TC-ADM-04** | Admin Confirm Already Confirmed Booking | `PATCH /api/admin/bookings/1/confirm`<br>Header: Admin Token | Fails: `"Only pending bookings can be confirmed."` | `400 Bad Request` |
| **TC-ADM-05** | Admin Confirm When Room Sold Out | `PATCH /api/admin/bookings/1/confirm`<br>Header: Admin Token when room inventory reached 0 | Transaction rolls back. Fails: `"No rooms available for 2026-08-20. Cannot confirm booking."` | `400 Bad Request` |
| **TC-ADM-06** | Admin Reject Pending Booking | `PATCH /api/admin/bookings/1/reject`<br>Header: Admin Token | Status changes to `Rejected`. No inventory change occurs. | `200 OK` |
| **TC-ADM-07** | Admin Reject Already Confirmed Booking | `PATCH /api/admin/bookings/1/reject`<br>Header: Admin Token | Fails: `"Only pending bookings can be rejected."` | `400 Bad Request` |
| **TC-ADM-08** | Regular User Access Admin Bookings | `GET /api/admin/bookings`<br>Header: Customer User Token | Authorization middleware blocks request with `403 Forbidden`. | `403 Forbidden` |

---

## ⚡ Module 6: Concurrency & Transaction Edge Cases

| Test ID | Scenario Name | Test Steps & Input Data | Expected Result |
|---|---|---|---|
| **TC-CONC-01**| Concurrent Admin Confirmation Race | Two admins click "Confirm" simultaneously on two different pending bookings for the last available room (TotalRooms = 1). | **Transaction Isolation**: One transaction succeeds (`Confirmed`); the second transaction fails and rolls back with `"No rooms available..."`. Inventory `BookedRooms` does not exceed `TotalRooms`. |
| **TC-CONC-02**| Inventory Rollback On Multi-Night Failure | User books 3 nights (Day 1, Day 2, Day 3). Day 1 & 2 have available rooms, but Day 3 is sold out. Admin attempts to confirm. | Transaction rolls back completely. Inventory for Day 1 and Day 2 remains unchanged. Status stays `Pending` or errors cleanly. |
| **TC-CONC-03**| Inventory Restored Exactly On Cancellation | Booking for 5 nights cancelled by user. | `BookedRooms` decremented by exactly 1 for all 5 date records in `RoomInventory`. |
| **TC-CONC-04**| Database Auto-Migration & Seeding | Application started on a clean SQL database. | DB created, initial tables migrated, default Admin (`admin@hotel.com`) and default Hotel seeded cleanly without errors. |

---

## 💻 Module 7: Frontend UI & User Workflows

| Test ID | UI Flow | Action / Input | Expected UI Behavior |
|---|---|---|---|
| **TC-FE-01** | User Registration Form | Fill valid Name, Email, Password $\rightarrow$ Submit | Shows success message, stores JWT token in `localStorage`, redirects to Home page. |
| **TC-FE-02** | User Login Form | Enter invalid password $\rightarrow$ Submit | Displays alert error banner: `"Invalid email or password."` |
| **TC-FE-03** | Hotel Search Bar | Select City: "Cairo", click "Search" | Filters displayed hotel cards to show only Cairo hotels. |
| **TC-FE-04** | Hotel Details Page | Click on hotel card | Navigates to details view, renders hotel info, room types, prices, and availability calendar. |
| **TC-FE-05** | Submit Booking Request | Select Check-In & Check-Out dates $\rightarrow$ Click "Book Now" | Sends HTTP POST request. Shows confirmation toast: `"Booking Request Submitted (Status: PENDING)"`. |
| **TC-FE-06** | My Bookings Dashboard | Navigate to `/my-bookings` | Displays user's reservations table with status badges (`PENDING` yellow, `CONFIRMED` green, `REJECTED` red, `CANCELLED` gray). |
| **TC-FE-07** | Cancel Booking Button | Click "Cancel Booking" on a confirmed reservation | Confirmation modal appears. On confirm, badge updates to `CANCELLED` and "Cancel" button is disabled. |
| **TC-FE-08** | Admin Login | Login as `admin@hotel.com` | Navbar renders "Admin Dashboard" link. |
| **TC-FE-09** | Admin Hotel Management | Add New Hotel form submission | New hotel immediately renders in admin table. |
| **TC-FE-10** | Admin Inventory Setup | Select Room Type & Date $\rightarrow$ Set Total Rooms = 10 | Stock updated in system. |
| **TC-FE-11** | Admin Pending Reservations | Navigate to Admin Bookings tab | Table shows pending reservations with "Confirm" and "Reject" action buttons. |
| **TC-FE-12** | Admin Confirm Click | Click "Confirm" on pending reservation | Row status updates to `CONFIRMED` in real-time. |
