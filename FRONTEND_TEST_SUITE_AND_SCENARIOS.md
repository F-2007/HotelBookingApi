# 💻 Frontend Test Suite & E2E Verification Scenarios

This document outlines the testing suite and verification scenarios for the **Frontend (User & Admin UI)**. It ensures that the client interface correctly communicates with the backend REST API, updates UI state in real-time, and gracefully handles validation errors.

---

## 📋 1. Frontend Test Matrix

### Module 1: User Auth & Local Storage Management
| Test ID | Scenario | Steps | Expected UI & Storage State |
|---|---|---|---|
| **FE-AUTH-01** | User Registration | Fill Name, Email, Password $\rightarrow$ Click "Register" | Token saved in `localStorage.setItem('token', ...)` and `localStorage.setItem('user', ...)`. User redirected to main search page. |
| **FE-AUTH-02** | User Login | Fill credentials $\rightarrow$ Click "Login" | Navbar updates to show `"Hello, Jane!"` and `"Logout"` button. |
| **FE-AUTH-03** | Auth Failure Error Alert | Enter wrong password $\rightarrow$ Click "Login" | Error banner displays: `"Invalid email or password."`. Token NOT saved. |
| **FE-AUTH-04** | User Logout | Click "Logout" button | `localStorage.clear()` executed. Navbar reverts to showing "Login" / "Register" buttons. |

---

### Module 2: Hotel Search & Details Page
| Test ID | Scenario | Steps | Expected UI & Storage State |
|---|---|---|---|
| **FE-SRCH-01** | Initial Hotel List Load | Open `index.html` | JS triggers `GET /api/hotels`. Hotel cards render with image, city, stars, and price. |
| **FE-SRCH-02** | Search by City Filter | Type `"Cairo"` in search box $\rightarrow$ Click "Search" | Cards filtered to show only Cairo hotels. Empty state message shown if no matches found. |
| **FE-SRCH-03** | View Hotel Details | Click "View Rooms" on a hotel card | Navigates to details view. Displays hotel info and list of room types with capacity and bed types. |

---

### Module 3: Booking Request Submission
| Test ID | Scenario | Steps | Expected UI & Storage State |
|---|---|---|---|
| **FE-BOOK-01** | Date Selector Validation | Select Check-In date after Check-Out date | UI displays validation message: *"Check-in date must be before check-out date."* Submit button disabled. |
| **FE-BOOK-02** | Successful Booking Request | Select valid dates $\rightarrow$ Click "Book Now" | Sends `POST /api/bookings`. Success alert shown: *"Booking Request Submitted! Status: PENDING"*. |
| **FE-BOOK-03** | Unauthenticated Booking | Click "Book Now" while logged out | Modal pops up prompting user to Login or Register first. |

---

### Module 4: My Bookings Dashboard
| Test ID | Scenario | Steps | Expected UI & Storage State |
|---|---|---|---|
| **FE-DASH-01** | Render Personal Bookings | Navigate to `my-bookings.html` | `GET /api/me/bookings` populates table. Status badges rendered with appropriate color coding: |
| | | | - `PENDING` $\rightarrow$ Yellow badge (`bg-warning`) |
| | | | - `CONFIRMED` $\rightarrow$ Green badge (`bg-success`) |
| | | | - `REJECTED` $\rightarrow$ Red badge (`bg-danger`) |
| | | | - `CANCELLED` $\rightarrow$ Secondary badge (`bg-secondary`) |
| **FE-DASH-02** | Cancel Confirmed Reservation | Click "Cancel Reservation" button on confirmed row | Confirmation dialog pops up. On confirm, PATCH request sent, row status badge updates to `CANCELLED`, Cancel button is disabled. |

---

### Module 5: Admin Dashboard Workflows
| Test ID | Scenario | Steps | Expected UI & Storage State |
|---|---|---|---|
| **FE-ADM-01** | Admin Reservation Table | Log in as Admin $\rightarrow$ Open Admin Dashboard | `GET /api/admin/bookings` populates reservations grid. |
| **FE-ADM-02** | Confirm Booking Click | Click "Confirm" on pending reservation row | Sends `PATCH /api/admin/bookings/{id}/confirm`. Status badge updates to `CONFIRMED`. |
| **FE-ADM-03** | Reject Booking Click | Click "Reject" on pending reservation row | Sends `PATCH /api/admin/bookings/{id}/reject`. Status badge updates to `REJECTED`. |
| **FE-ADM-04** | Set Room Inventory UI | Select Room Type, Date, enter Count = 10 $\rightarrow$ Save | Sends `PUT /api/admin/room-inventory`. Success notification displayed. |

---

## 🛠️ 2. Automated Browser Console Integration Test Runner

You can copy and paste the JavaScript code block below into your **Browser Developer Console** (F12 $\rightarrow$ Console) while running the application to execute a complete end-to-end API integration smoke test:

```javascript
// =====================================================================
// 🚀 FRONTEND API AUTOMATED SMOKE TEST SUITE
// Run this directly in the Browser Console (F12) while backend is running
// =====================================================================
(async function runFrontendSmokeTest() {
    const API_BASE = "http://localhost:5086/api";
    console.log("%c🧪 Starting Hotel Booking API Smoke Tests...", "color: #007bff; font-weight: bold; font-size: 14px;");

    let testCount = 0;
    let passedCount = 0;

    function assert(condition, testName) {
        testCount++;
        if (condition) {
            passedCount++;
            console.log(`%c[PASS] ${testName}`, "color: #28a745; font-weight: bold;");
        } else {
            console.error(`[FAIL] ${testName}`);
        }
    }

    try {
        // Test 1: Fetch Hotels
        const hotelsRes = await fetch(`${API_BASE}/hotels`);
        assert(hotelsRes.status === 200, "TC-FE-API-01: Public GET /api/hotels returns 200 OK");
        const hotels = await hotelsRes.json();
        assert(Array.isArray(hotels), "TC-FE-API-02: Hotels endpoint returns array");

        // Test 2: Admin Login
        const loginRes = await fetch(`${API_BASE}/auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email: "admin@hotel.com", password: "Admin123!" })
        });
        assert(loginRes.status === 200, "TC-FE-API-03: Admin login succeeds with 200 OK");
        const adminData = await loginRes.json();
        assert(adminData.role === "Admin", "TC-FE-API-04: Admin token contains Admin role");

        // Test 3: Set Inventory
        const dateStr = new Date(Date.now() + 86400000 * 10).toISOString().split('T')[0];
        const invRes = await fetch(`${API_BASE}/admin/room-inventory`, {
            method: "PUT",
            headers: { 
                "Content-Type": "application/json",
                "Authorization": `Bearer ${adminData.token}`
            },
            body: JSON.stringify({ roomTypeId: 1, date: dateStr, totalRooms: 5 })
        });
        assert(invRes.status === 200, "TC-FE-API-05: Admin can update room inventory");

        // Test 4: Register New Test User
        const uniqueEmail = `testuser_${Date.now()}@example.com`;
        const regRes = await fetch(`${API_BASE}/auth/register`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ name: "Console Tester", email: uniqueEmail, password: "TestPassword123!" })
        });
        assert(regRes.status === 200, "TC-FE-API-06: User registration succeeds");
        const userData = await regRes.json();

        // Summary
        console.log(`%c=========================================`, "color: #007bff;");
        console.log(`%c🎉 TEST COMPLETE: ${passedCount}/${testCount} Passed!`, "color: #28a745; font-weight: bold; font-size: 14px;");

    } catch (err) {
        console.error("Test suite encountered error:", err);
    }
})();
```
