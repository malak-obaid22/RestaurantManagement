# Test results

Run on 2026-12-16T00:06:25 against http://localhost:5149 (ASP.NET Core 8 API, SQL Server, fresh database from the migration).

**152 of 152 requests passed.** Each row is one request from the Postman collection;
the same list runs with `python tests/api_tests.py run`.

| # | Folder | Request | Expected | Got | ms | Result |
|---|---|---|---|---|---|---|
| 1 | 01 Auth | Login as Admin | 200 | 200 | 369 | pass |
| 2 | 01 Auth | Login as Manager | 200 | 200 | 68 | pass |
| 3 | 01 Auth | Login as Cashier | 200 | 200 | 64 | pass |
| 4 | 01 Auth | Login as Chef | 200 | 200 | 63 | pass |
| 5 | 01 Auth | Login as Waiter | 200 | 200 | 65 | pass |
| 6 | 01 Auth | Login as Customer | 200 | 200 | 95 | pass |
| 7 | 01 Auth | Login with wrong password (401) | 401 | 401 | 64 | pass |
| 8 | 01 Auth | Register new customer | 200 | 200 | 135 | pass |
| 9 | 01 Auth | Register same email again (409) | 409 | 409 | 6 | pass |
| 10 | 01 Auth | Register with weak password (400) | 400 | 400 | 8 | pass |
| 11 | 01 Auth | Register with a phone already on file (409) | 409 | 409 | 11 | pass |
| 12 | 01 Auth | Who am I | 200 | 200 | 51 | pass |
| 13 | 01 Auth | Who am I without token (401) | 401 | 401 | 6 | pass |
| 14 | 01 Auth | Refresh token (rotation) | 200 | 200 | 53 | pass |
| 15 | 01 Auth | Reuse the old refresh token (401) | 401 | 401 | 20 | pass |
| 16 | 01 Auth | Rotated token also revoked after reuse (401) | 401 | 401 | 7 | pass |
| 17 | 01 Auth | Login again | 200 | 200 | 62 | pass |
| 18 | 01 Auth | Logout | 200 | 200 | 15 | pass |
| 19 | 01 Auth | Refresh after logout (401) | 401 | 401 | 7 | pass |
| 20 | 02 Roles | List roles (Admin) | 200 | 200 | 28 | pass |
| 21 | 02 Roles | List roles as Waiter (403) | 403 | 403 | 7 | pass |
| 22 | 02 Roles | Create role | 201 | 201 | 39 | pass |
| 23 | 02 Roles | Update role | 200 | 200 | 29 | pass |
| 24 | 02 Roles | Rename built-in role (400) | 400 | 400 | 7 | pass |
| 25 | 02 Roles | Delete built-in role (400) | 400 | 400 | 10 | pass |
| 26 | 02 Roles | Search roles | 200 | 200 | 25 | pass |
| 27 | 02 Roles | Delete custom role | 200 | 200 | 23 | pass |
| 28 | 03 Users | Create staff user | 201 | 201 | 85 | pass |
| 29 | 03 Users | Create user with used email (409) | 409 | 409 | 7 | pass |
| 30 | 03 Users | Create user with unknown role (400) | 400 | 400 | 10 | pass |
| 31 | 03 Users | Filter users by role + sort | 200 | 200 | 26 | pass |
| 32 | 03 Users | Search users | 200 | 200 | 17 | pass |
| 33 | 03 Users | Get user by id | 200 | 200 | 9 | pass |
| 34 | 03 Users | Update user | 200 | 200 | 28 | pass |
| 35 | 03 Users | New user logs in | 200 | 200 | 65 | pass |
| 36 | 03 Users | New user can read tables | 200 | 200 | 30 | pass |
| 37 | 03 Users | Admin deactivates the user | 200 | 200 | 25 | pass |
| 38 | 03 Users | Old token stops working at once (401) | 401 | 401 | 5 | pass |
| 39 | 03 Users | Deactivated user cannot log in (401) | 401 | 401 | 59 | pass |
| 40 | 03 Users | Admin reactivates the user | 200 | 200 | 14 | pass |
| 41 | 03 Users | Admin deactivates self (400) | 400 | 400 | 9 | pass |
| 42 | 03 Users | Delete user who took orders (409) | 409 | 409 | 14 | pass |
| 43 | 03 Users | Get missing user (404) | 404 | 404 | 6 | pass |
| 44 | 04 Employees | Create employee for the new user (1:1) | 201 | 201 | 62 | pass |
| 45 | 04 Employees | Second employee for same user (409) | 409 | 409 | 8 | pass |
| 46 | 04 Employees | Employee for a customer account (400) | 400 | 400 | 7 | pass |
| 47 | 04 Employees | Filter by salary range | 200 | 200 | 27 | pass |
| 48 | 04 Employees | Update employee | 200 | 200 | 22 | pass |
| 49 | 04 Employees | Manager deletes employee (403, Admin only) | 403 | 403 | 5 | pass |
| 50 | 04 Employees | Admin deletes employee | 200 | 200 | 16 | pass |
| 51 | 04 Employees | Delete the test user | 200 | 200 | 24 | pass |
| 52 | 05 Customers | Create customer | 201 | 201 | 32 | pass |
| 53 | 05 Customers | Create with used phone (409) | 409 | 409 | 8 | pass |
| 54 | 05 Customers | Filter customers with an account | 200 | 200 | 26 | pass |
| 55 | 05 Customers | Sort by loyalty points desc | 200 | 200 | 17 | pass |
| 56 | 05 Customers | Update customer | 200 | 200 | 25 | pass |
| 57 | 05 Customers | Chef cannot read customers (403) | 403 | 403 | 5 | pass |
| 58 | 05 Customers | Delete customer with orders (409) | 409 | 409 | 13 | pass |
| 59 | 06 Categories | List categories (no login) | 200 | 200 | 6 | pass |
| 60 | 06 Categories | Waiter cannot create (403) | 403 | 403 | 4 | pass |
| 61 | 06 Categories | Create category | 201 | 201 | 37 | pass |
| 62 | 06 Categories | Duplicate name (409) | 409 | 409 | 6 | pass |
| 63 | 06 Categories | Missing name (400) | 400 | 400 | 4 | pass |
| 64 | 06 Categories | Update category | 200 | 200 | 25 | pass |
| 65 | 06 Categories | Filter empty categories | 200 | 200 | 18 | pass |
| 66 | 06 Categories | Delete category that has items (409) | 409 | 409 | 14 | pass |
| 67 | 07 Menu Items | Filter: available grills between 30 and 70 | 200 | 200 | 55 | pass |
| 68 | 07 Menu Items | Search menu | 200 | 200 | 25 | pass |
| 69 | 07 Menu Items | Unknown sortBy (400) | 400 | 400 | 5 | pass |
| 70 | 07 Menu Items | minPrice above maxPrice (400) | 400 | 400 | 3 | pass |
| 71 | 07 Menu Items | Page size is capped at 100 | 200 | 200 | 20 | pass |
| 72 | 07 Menu Items | Create item with recipe (M:M) | 201 | 201 | 111 | pass |
| 73 | 07 Menu Items | Recipe with the same ingredient twice (400) | 400 | 400 | 9 | pass |
| 74 | 07 Menu Items | Recipe with unknown ingredient (400) | 400 | 400 | 8 | pass |
| 75 | 07 Menu Items | Update item and change recipe | 200 | 200 | 45 | pass |
| 76 | 07 Menu Items | Delete item used in orders (409) | 409 | 409 | 19 | pass |
| 77 | 08 Stock | Create supplier | 201 | 201 | 43 | pass |
| 78 | 08 Stock | Update supplier | 200 | 200 | 22 | pass |
| 79 | 08 Stock | Low stock report | 200 | 200 | 29 | pass |
| 80 | 08 Stock | Chef adds ingredient | 201 | 201 | 50 | pass |
| 81 | 08 Stock | Ingredient with unknown supplier (400) | 400 | 400 | 10 | pass |
| 82 | 08 Stock | Negative stock is rejected (400) | 400 | 400 | 9 | pass |
| 83 | 08 Stock | Chef cannot delete (403) | 403 | 403 | 4 | pass |
| 84 | 08 Stock | Delete ingredient used in a recipe (409) | 409 | 409 | 20 | pass |
| 85 | 08 Stock | Delete supplier (ingredient stays, supplier set to null) | 200 | 200 | 15 | pass |
| 86 | 08 Stock | Ingredient now has no supplier | 200 | 200 | 10 | pass |
| 87 | 08 Stock | Delete the test ingredient | 200 | 200 | 11 | pass |
| 88 | 09 Tables | Waiter lists big tables | 200 | 200 | 16 | pass |
| 89 | 09 Tables | Filter out-of-service tables | 200 | 200 | 17 | pass |
| 90 | 09 Tables | Waiter cannot add tables (403) | 403 | 403 | 5 | pass |
| 91 | 09 Tables | Create table | 201 | 201 | 41 | pass |
| 92 | 09 Tables | Duplicate table number (409) | 409 | 409 | 7 | pass |
| 93 | 09 Tables | Update table | 200 | 200 | 22 | pass |
| 94 | 09 Tables | Delete table | 200 | 200 | 23 | pass |
| 95 | 10 Reservations | Customer books for themselves | 201 | 201 | 74 | pass |
| 96 | 10 Reservations | Customer sees only own reservations | 200 | 200 | 26 | pass |
| 97 | 10 Reservations | Customer opens someone else's (404) | 404 | 404 | 11 | pass |
| 98 | 10 Reservations | Customer tries to confirm (403) | 403 | 403 | 21 | pass |
| 99 | 10 Reservations | Same table 30 minutes later (409) | 409 | 409 | 14 | pass |
| 100 | 10 Reservations | Customer cancels | 200 | 200 | 13 | pass |
| 101 | 10 Reservations | Slot is free after the cancel | 201 | 201 | 35 | pass |
| 102 | 10 Reservations | Restoring the cancelled booking now overlaps (409) | 409 | 409 | 11 | pass |
| 103 | 10 Reservations | Staff must give customerId (400) | 400 | 400 | 5 | pass |
| 104 | 10 Reservations | Party bigger than table (400) | 400 | 400 | 8 | pass |
| 105 | 10 Reservations | Out-of-service table (400) | 400 | 400 | 7 | pass |
| 106 | 10 Reservations | Date in the past (400) | 400 | 400 | 5 | pass |
| 107 | 10 Reservations | Filter by status and date range | 200 | 200 | 19 | pass |
| 108 | 10 Reservations | Manager deletes reservation | 200 | 200 | 12 | pass |
| 109 | 11 Orders | Waiter creates dine-in order | 201 | 201 | 152 | pass |
| 110 | 11 Orders | Table 2 is now Occupied | 200 | 200 | 8 | pass |
| 111 | 11 Orders | Unavailable item (400) | 400 | 400 | 7 | pass |
| 112 | 11 Orders | Dine-in without a table (400) | 400 | 400 | 7 | pass |
| 113 | 11 Orders | Empty order (400) | 400 | 400 | 5 | pass |
| 114 | 11 Orders | More than 50 lines (400) | 400 | 400 | 5 | pass |
| 115 | 11 Orders | Chef cannot create orders (403) | 403 | 403 | 3 | pass |
| 116 | 11 Orders | Edit pending order | 200 | 200 | 51 | pass |
| 117 | 11 Orders | Chef cannot mark Served (403) | 403 | 403 | 13 | pass |
| 118 | 11 Orders | Chef starts preparing | 200 | 200 | 17 | pass |
| 119 | 11 Orders | Edit after preparing started (400) | 400 | 400 | 7 | pass |
| 120 | 11 Orders | Skip a step: Preparing to Served (400) | 400 | 400 | 7 | pass |
| 121 | 11 Orders | Chef marks Ready | 200 | 200 | 10 | pass |
| 122 | 11 Orders | Paid cannot be set by hand (400) | 400 | 400 | 6 | pass |
| 123 | 11 Orders | Waiter serves | 200 | 200 | 10 | pass |
| 124 | 11 Orders | Search by order number | 200 | 200 | 43 | pass |
| 125 | 11 Orders | Filter by status, total and sort | 200 | 200 | 36 | pass |
| 126 | 12 Payments | Waiter cannot take payment (403) | 403 | 403 | 3 | pass |
| 127 | 12 Payments | Amount below total (400) | 400 | 400 | 18 | pass |
| 128 | 12 Payments | Cashier takes cash payment | 201 | 201 | 66 | pass |
| 129 | 12 Payments | Order is now Paid | 200 | 200 | 10 | pass |
| 130 | 12 Payments | Table 2 is free again | 200 | 200 | 6 | pass |
| 131 | 12 Payments | Loyalty points added (5 + 71) | 200 | 200 | 7 | pass |
| 132 | 12 Payments | Pay the same order twice (409) | 409 | 409 | 9 | pass |
| 133 | 12 Payments | Delete a paid order (409) | 409 | 409 | 10 | pass |
| 134 | 12 Payments | Filter payments by method | 200 | 200 | 28 | pass |
| 135 | 12 Payments | Manager fixes the method | 200 | 200 | 25 | pass |
| 136 | 12 Payments | Cashier cannot refund (403) | 403 | 403 | 5 | pass |
| 137 | 12 Payments | Admin refunds (delete payment) | 200 | 200 | 42 | pass |
| 138 | 12 Payments | Order is back to Served | 200 | 200 | 5 | pass |
| 139 | 12 Payments | Refund makes table 2 busy again | 200 | 200 | 6 | pass |
| 140 | 12 Payments | Points taken back | 200 | 200 | 6 | pass |
| 141 | 12 Payments | Pay again by card | 201 | 201 | 41 | pass |
| 142 | 12 Payments | Table 2 free after paying again | 200 | 200 | 5 | pass |
| 143 | 13 Order Cancel | Takeaway order | 201 | 201 | 37 | pass |
| 144 | 13 Order Cancel | Cancel it | 200 | 200 | 17 | pass |
| 145 | 13 Order Cancel | Cancelled order cannot be paid (400) | 400 | 400 | 6 | pass |
| 146 | 13 Order Cancel | Delete cancelled order | 200 | 200 | 16 | pass |
| 147 | 14 Errors | Unknown route returns standard 404 | 404 | 404 | 3 | pass |
| 148 | 14 Errors | Broken JSON (400) | 400 | 400 | 5 | pass |
| 149 | 14 Errors | Wrong id type (404) | 404 | 404 | 2 | pass |
| 150 | 14 Errors | Fake token (401) | 401 | 401 | 6 | pass |
| 151 | 14 Errors | Delete test menu item | 200 | 200 | 17 | pass |
| 152 | 14 Errors | Delete test category | 200 | 200 | 12 | pass |
