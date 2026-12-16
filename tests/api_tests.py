"""
End-to-end tests for the Restaurant Management API.

One list of steps is used twice:
  python api_tests.py run [results.json]       -> sends every request to the running API and checks the answers
  python api_tests.py postman [collection.json] -> writes the Postman collection with the same requests and checks

Each step: (folder, name, method, path, token, body, expected status, checks, captures)
checks:   list of (json path, op, value)   ops: ==, >=, <=, contains, every==, len>=, len==
captures: {variable: json path}
"""
import datetime as dt
import json
import sys
import time
import urllib.error
import urllib.request

BASE = "http://localhost:5149"


def S(folder, name, method, path, token=None, body=None, status=200, checks=None, captures=None, raw=None):
    return dict(folder=folder, name=name, method=method, path=path, token=token, body=body,
                status=status, checks=checks or [], captures=captures or {}, raw=raw)


OK = [("success", "==", True)]
FAIL = [("success", "==", False)]

STEPS = [
    # ---------------- Auth ----------------
    S("01 Auth", "Login as Admin", "POST", "/api/auth/login", body={"email": "admin@restaurant.local", "password": "Admin@1234"},
      checks=OK + [("data.user.roleName", "==", "Admin")], captures={"adminToken": "data.accessToken"}),
    S("01 Auth", "Login as Manager", "POST", "/api/auth/login", body={"email": "manager@restaurant.local", "password": "Manager@1234"},
      checks=OK, captures={"managerToken": "data.accessToken"}),
    S("01 Auth", "Login as Cashier", "POST", "/api/auth/login", body={"email": "cashier@restaurant.local", "password": "Cashier@1234"},
      checks=OK, captures={"cashierToken": "data.accessToken"}),
    S("01 Auth", "Login as Chef", "POST", "/api/auth/login", body={"email": "chef@restaurant.local", "password": "Chef@1234"},
      checks=OK, captures={"chefToken": "data.accessToken"}),
    S("01 Auth", "Login as Waiter", "POST", "/api/auth/login", body={"email": "waiter@restaurant.local", "password": "Waiter@1234"},
      checks=OK, captures={"waiterToken": "data.accessToken"}),
    S("01 Auth", "Login as Customer", "POST", "/api/auth/login", body={"email": "customer@restaurant.local", "password": "Customer@1234"},
      checks=OK + [("data.user.roleName", "==", "Customer")], captures={"customerToken": "data.accessToken"}),
    S("01 Auth", "Login with wrong password (401)", "POST", "/api/auth/login", body={"email": "admin@restaurant.local", "password": "wrong-Pass1"},
      status=401, checks=FAIL + [("message", "==", "Invalid email or password.")]),
    S("01 Auth", "Register new customer", "POST", "/api/auth/register",
      body={"fullName": "Test Customer {{runId}}", "email": "new{{runId}}@example.com", "phone": "{{newPhone}}", "password": "Secret@123"},
      checks=OK + [("data.user.roleName", "==", "Customer")],
      captures={"newCustomerToken": "data.accessToken", "newRefreshToken": "data.refreshToken"}),
    S("01 Auth", "Register same email again (409)", "POST", "/api/auth/register",
      body={"fullName": "Test Customer", "email": "new{{runId}}@example.com", "phone": "0500000000", "password": "Secret@123"},
      status=409, checks=FAIL),
    S("01 Auth", "Register with weak password (400)", "POST", "/api/auth/register",
      body={"fullName": "Weak", "email": "weak{{runId}}@example.com", "phone": "0500000001", "password": "abc"},
      status=400, checks=FAIL + [("message", "==", "Validation failed."), ("errors", "len>=", 1)]),
    S("01 Auth", "Register with a phone already on file (409)", "POST", "/api/auth/register",
      body={"fullName": "Not Omar", "email": "notomar{{runId}}@example.com", "phone": "0599000002", "password": "Secret@123"},
      status=409, checks=FAIL + [("message", "contains", "already on file")]),
    S("01 Auth", "Who am I", "GET", "/api/auth/me", token="newCustomerToken",
      checks=OK + [("data.email", "==", "new{{runId}}@example.com")]),
    S("01 Auth", "Who am I without token (401)", "GET", "/api/auth/me", status=401,
      checks=FAIL + [("message", "contains", "Authentication required")]),
    S("01 Auth", "Refresh token (rotation)", "POST", "/api/auth/refresh", body={"refreshToken": "{{newRefreshToken}}"},
      checks=OK, captures={"rotatedRefreshToken": "data.refreshToken", "newCustomerToken": "data.accessToken"}),
    S("01 Auth", "Reuse the old refresh token (401)", "POST", "/api/auth/refresh", body={"refreshToken": "{{newRefreshToken}}"},
      status=401, checks=FAIL),
    S("01 Auth", "Rotated token also revoked after reuse (401)", "POST", "/api/auth/refresh", body={"refreshToken": "{{rotatedRefreshToken}}"},
      status=401, checks=FAIL),
    S("01 Auth", "Login again", "POST", "/api/auth/login", body={"email": "new{{runId}}@example.com", "password": "Secret@123"},
      checks=OK, captures={"newCustomerToken": "data.accessToken", "newRefreshToken": "data.refreshToken"}),
    S("01 Auth", "Logout", "POST", "/api/auth/logout", token="newCustomerToken", body={"refreshToken": "{{newRefreshToken}}"}, checks=OK),
    S("01 Auth", "Refresh after logout (401)", "POST", "/api/auth/refresh", body={"refreshToken": "{{newRefreshToken}}"}, status=401, checks=FAIL),

    # ---------------- Roles ----------------
    S("02 Roles", "List roles (Admin)", "GET", "/api/roles?sortBy=name", token="adminToken", checks=OK + [("data.totalCount", ">=", 6)]),
    S("02 Roles", "List roles as Waiter (403)", "GET", "/api/roles", token="waiterToken", status=403, checks=FAIL),
    S("02 Roles", "Create role", "POST", "/api/roles", token="adminToken", body={"name": "Host {{runId}}", "description": "Greets guests"},
      status=201, checks=OK + [("data.isSystem", "==", False)], captures={"roleId": "data.id"}),
    S("02 Roles", "Update role", "PUT", "/api/roles/{{roleId}}", token="adminToken", body={"name": "Host {{runId}}", "description": "Greets and seats guests"},
      checks=OK + [("data.description", "==", "Greets and seats guests")]),
    S("02 Roles", "Rename built-in role (400)", "PUT", "/api/roles/1", token="adminToken", body={"name": "SuperAdmin"}, status=400, checks=FAIL),
    S("02 Roles", "Delete built-in role (400)", "DELETE", "/api/roles/1", token="adminToken", status=400, checks=FAIL),
    S("02 Roles", "Search roles", "GET", "/api/roles?search=Host%20{{runId}}", token="adminToken", checks=OK + [("data.totalCount", "==", 1)]),
    S("02 Roles", "Delete custom role", "DELETE", "/api/roles/{{roleId}}", token="adminToken", checks=OK),

    # ---------------- Users ----------------
    S("03 Users", "Create staff user", "POST", "/api/users", token="adminToken",
      body={"fullName": "Rami Waiter {{runId}}", "email": "rami{{runId}}@restaurant.local", "password": "Waiter@5678", "roleId": 5, "isActive": True},
      status=201, checks=OK + [("data.roleName", "==", "Waiter")], captures={"userId": "data.id"}),
    S("03 Users", "Create user with used email (409)", "POST", "/api/users", token="adminToken",
      body={"fullName": "Dup User", "email": "admin@restaurant.local", "password": "Waiter@5678", "roleId": 5}, status=409, checks=FAIL),
    S("03 Users", "Create user with unknown role (400)", "POST", "/api/users", token="adminToken",
      body={"fullName": "No Role", "email": "norole{{runId}}@restaurant.local", "password": "Waiter@5678", "roleId": 999}, status=400, checks=FAIL),
    S("03 Users", "Filter users by role + sort", "GET", "/api/users?roleId=5&sortBy=email&sortDirection=desc", token="adminToken",
      checks=OK + [("data.items", "every==", ("roleName", "Waiter"))]),
    S("03 Users", "Search users", "GET", "/api/users?search=Sara", token="adminToken", checks=OK + [("data.items.0.email", "==", "manager@restaurant.local")]),
    S("03 Users", "Get user by id", "GET", "/api/users/{{userId}}", token="adminToken", checks=OK),
    S("03 Users", "Update user", "PUT", "/api/users/{{userId}}", token="adminToken",
      body={"fullName": "Rami Head Waiter {{runId}}", "email": "rami{{runId}}@restaurant.local", "roleId": 5, "isActive": True},
      checks=OK + [("data.fullName", "==", "Rami Head Waiter {{runId}}")]),
    S("03 Users", "New user logs in", "POST", "/api/auth/login", body={"email": "rami{{runId}}@restaurant.local", "password": "Waiter@5678"},
      checks=OK, captures={"ramiToken": "data.accessToken"}),
    S("03 Users", "New user can read tables", "GET", "/api/tables", token="ramiToken", checks=OK),
    S("03 Users", "Admin deactivates the user", "PUT", "/api/users/{{userId}}", token="adminToken",
      body={"fullName": "Rami Head Waiter {{runId}}", "email": "rami{{runId}}@restaurant.local", "roleId": 5, "isActive": False},
      checks=OK + [("data.isActive", "==", False)]),
    S("03 Users", "Old token stops working at once (401)", "GET", "/api/tables", token="ramiToken", status=401,
      checks=FAIL + [("message", "contains", "disabled or its role changed")]),
    S("03 Users", "Deactivated user cannot log in (401)", "POST", "/api/auth/login",
      body={"email": "rami{{runId}}@restaurant.local", "password": "Waiter@5678"}, status=401, checks=FAIL),
    S("03 Users", "Admin reactivates the user", "PUT", "/api/users/{{userId}}", token="adminToken",
      body={"fullName": "Rami Head Waiter {{runId}}", "email": "rami{{runId}}@restaurant.local", "roleId": 5, "isActive": True},
      checks=OK + [("data.isActive", "==", True)]),
    S("03 Users", "Admin deactivates self (400)", "PUT", "/api/users/1", token="adminToken",
      body={"fullName": "Ahmad Odeh", "email": "admin@restaurant.local", "roleId": 1, "isActive": False}, status=400, checks=FAIL),
    S("03 Users", "Delete user who took orders (409)", "DELETE", "/api/users/5", token="adminToken", status=409, checks=FAIL),
    S("03 Users", "Get missing user (404)", "GET", "/api/users/999999", token="adminToken", status=404, checks=FAIL),

    # ---------------- Employees ----------------
    S("04 Employees", "Create employee for the new user (1:1)", "POST", "/api/employees", token="managerToken",
      body={"userId": "{{userId}}", "position": "Waiter", "phone": "0599111222", "monthlySalary": 3300, "hireDate": "2026-12-01"},
      status=201, checks=OK + [("data.fullName", "==", "Rami Head Waiter {{runId}}")], captures={"employeeId": "data.id"}),
    S("04 Employees", "Second employee for same user (409)", "POST", "/api/employees", token="managerToken",
      body={"userId": "{{userId}}", "position": "Waiter", "phone": "0599111222", "monthlySalary": 3300, "hireDate": "2026-12-01"},
      status=409, checks=FAIL),
    S("04 Employees", "Employee for a customer account (400)", "POST", "/api/employees", token="managerToken",
      body={"userId": 6, "position": "Waiter", "phone": "0599111333", "monthlySalary": 3000, "hireDate": "2026-12-01"}, status=400, checks=FAIL),
    S("04 Employees", "Filter by salary range", "GET", "/api/employees?minSalary=5000&maxSalary=8000&sortBy=monthlySalary", token="managerToken",
      checks=OK + [("data.totalCount", "==", 2), ("data.items.0.monthlySalary", "==", 6500)]),
    S("04 Employees", "Update employee", "PUT", "/api/employees/{{employeeId}}", token="managerToken",
      body={"position": "Senior Waiter", "phone": "0599111222", "monthlySalary": 3600, "hireDate": "2026-12-01"},
      checks=OK + [("data.monthlySalary", "==", 3600)]),
    S("04 Employees", "Manager deletes employee (403, Admin only)", "DELETE", "/api/employees/{{employeeId}}", token="managerToken", status=403, checks=FAIL),
    S("04 Employees", "Admin deletes employee", "DELETE", "/api/employees/{{employeeId}}", token="adminToken", checks=OK),
    S("04 Employees", "Delete the test user", "DELETE", "/api/users/{{userId}}", token="adminToken", checks=OK),

    # ---------------- Customers ----------------
    S("05 Customers", "Create customer", "POST", "/api/customers", token="waiterToken",
      body={"fullName": "Walk-in {{runId}}", "phone": "{{walkinPhone}}", "email": "walkin{{runId}}@example.com"},
      status=201, checks=OK + [("data.hasAccount", "==", False)], captures={"customerId": "data.id"}),
    S("05 Customers", "Create with used phone (409)", "POST", "/api/customers", token="waiterToken",
      body={"fullName": "Copy Cat", "phone": "0599000002"}, status=409, checks=FAIL),
    S("05 Customers", "Filter customers with an account", "GET", "/api/customers?hasAccount=true", token="cashierToken",
      checks=OK + [("data.items", "every==", ("hasAccount", True))]),
    S("05 Customers", "Sort by loyalty points desc", "GET", "/api/customers?sortBy=loyaltyPoints&sortDirection=desc&pageSize=1", token="cashierToken",
      checks=OK + [("data.pageSize", "==", 1), ("data.items", "len==", 1)]),
    S("05 Customers", "Update customer", "PUT", "/api/customers/{{customerId}}", token="waiterToken",
      body={"fullName": "Walk-in Guest {{runId}}", "phone": "{{walkinPhone}}", "loyaltyPoints": 5}, checks=OK + [("data.loyaltyPoints", "==", 5)]),
    S("05 Customers", "Chef cannot read customers (403)", "GET", "/api/customers", token="chefToken", status=403, checks=FAIL),
    S("05 Customers", "Delete customer with orders (409)", "DELETE", "/api/customers/2", token="managerToken", status=409, checks=FAIL),

    # ---------------- Categories ----------------
    S("06 Categories", "List categories (no login)", "GET", "/api/categories", checks=OK + [("data.items.0.name", "==", "Starters")]),
    S("06 Categories", "Waiter cannot create (403)", "POST", "/api/categories", token="waiterToken", body={"name": "Soups"}, status=403, checks=FAIL),
    S("06 Categories", "Create category", "POST", "/api/categories", token="managerToken",
      body={"name": "Soups {{runId}}", "description": "Hot soups", "displayOrder": 6}, status=201, checks=OK, captures={"categoryId": "data.id"}),
    S("06 Categories", "Duplicate name (409)", "POST", "/api/categories", token="managerToken", body={"name": "Desserts"}, status=409, checks=FAIL),
    S("06 Categories", "Missing name (400)", "POST", "/api/categories", token="managerToken", body={"description": "no name"}, status=400, checks=FAIL),
    S("06 Categories", "Update category", "PUT", "/api/categories/{{categoryId}}", token="managerToken",
      body={"name": "Soups {{runId}}", "description": "Lentil and freekeh soups", "displayOrder": 6}, checks=OK),
    S("06 Categories", "Filter empty categories", "GET", "/api/categories?hasItems=false", checks=OK + [("data.items", "every==", ("menuItemCount", 0))]),
    S("06 Categories", "Delete category that has items (409)", "DELETE", "/api/categories/1", token="managerToken", status=409, checks=FAIL),

    # ---------------- Menu items ----------------
    S("07 Menu Items", "Filter: available grills between 30 and 70", "GET",
      "/api/menu-items?categoryId=3&minPrice=30&maxPrice=70&isAvailable=true&sortBy=price",
      checks=OK + [("data.totalCount", "==", 2), ("data.items.0.name", "==", "Shish Tawook")]),
    S("07 Menu Items", "Search menu", "GET", "/api/menu-items?search=chicken", checks=OK + [("data.totalCount", ">=", 2)]),
    S("07 Menu Items", "Unknown sortBy (400)", "GET", "/api/menu-items?sortBy=colour", status=400, checks=FAIL + [("errors.0", "contains", "Allowed sortBy")]),
    S("07 Menu Items", "minPrice above maxPrice (400)", "GET", "/api/menu-items?minPrice=50&maxPrice=10", status=400, checks=FAIL),
    S("07 Menu Items", "Page size is capped at 100", "GET", "/api/menu-items?pageSize=5000", checks=OK + [("data.pageSize", "==", 100)]),
    S("07 Menu Items", "Create item with recipe (M:M)", "POST", "/api/menu-items", token="managerToken",
      body={"name": "Lentil Soup", "description": "Red lentils with cumin", "price": 14, "preparationMinutes": 10, "categoryId": "{{categoryId}}",
            "ingredients": [{"ingredientId": 6, "quantityRequired": 0.05}, {"ingredientId": 7, "quantityRequired": 0.01}]},
      status=201, checks=OK + [("data.ingredients", "len==", 2)], captures={"menuItemId": "data.id"}),
    S("07 Menu Items", "Recipe with the same ingredient twice (400)", "POST", "/api/menu-items", token="managerToken",
      body={"name": "Bad Soup", "price": 10, "categoryId": "{{categoryId}}",
            "ingredients": [{"ingredientId": 6, "quantityRequired": 1}, {"ingredientId": 6, "quantityRequired": 2}]},
      status=400, checks=FAIL),
    S("07 Menu Items", "Recipe with unknown ingredient (400)", "POST", "/api/menu-items", token="managerToken",
      body={"name": "Mystery Soup", "price": 10, "categoryId": "{{categoryId}}", "ingredients": [{"ingredientId": 99999, "quantityRequired": 1}]},
      status=400, checks=FAIL),
    S("07 Menu Items", "Update item and change recipe", "PUT", "/api/menu-items/{{menuItemId}}", token="managerToken",
      body={"name": "Lentil Soup", "description": "Red lentils, cumin, lemon", "price": 15, "preparationMinutes": 10, "categoryId": "{{categoryId}}",
            "isAvailable": True, "ingredients": [{"ingredientId": 6, "quantityRequired": 0.08}, {"ingredientId": 9, "quantityRequired": 0.02}]},
      checks=OK + [("data.price", "==", 15), ("data.ingredients", "len==", 2), ("data.ingredients.0.ingredientName", "==", "Lemons")]),
    S("07 Menu Items", "Delete item used in orders (409)", "DELETE", "/api/menu-items/5", token="managerToken", status=409, checks=FAIL),

    # ---------------- Suppliers + Ingredients ----------------
    S("08 Stock", "Create supplier", "POST", "/api/suppliers", token="managerToken",
      body={"name": "Jericho Farms {{runId}}", "contactName": "Ali", "phone": "022999000", "email": "farm{{runId}}@example.com"},
      status=201, checks=OK, captures={"supplierId": "data.id"}),
    S("08 Stock", "Update supplier", "PUT", "/api/suppliers/{{supplierId}}", token="managerToken",
      body={"name": "Jericho Farms {{runId}}", "contactName": "Ali Saeed", "phone": "022999000"}, checks=OK + [("data.contactName", "==", "Ali Saeed")]),
    S("08 Stock", "Low stock report", "GET", "/api/ingredients?lowStockOnly=true&sortBy=name", token="chefToken",
      checks=OK + [("data.items", "every==", ("isLowStock", True)), ("data.totalCount", ">=", 2)]),
    S("08 Stock", "Chef adds ingredient", "POST", "/api/ingredients", token="chefToken",
      body={"name": "Freekeh {{runId}}", "unit": "kg", "stockQuantity": 10, "reorderLevel": 2, "costPerUnit": 15, "supplierId": "{{supplierId}}"},
      status=201, checks=OK + [("data.supplierName", "==", "Jericho Farms {{runId}}")], captures={"ingredientId": "data.id"}),
    S("08 Stock", "Ingredient with unknown supplier (400)", "POST", "/api/ingredients", token="chefToken",
      body={"name": "Ghost {{runId}}", "unit": "kg", "supplierId": 99999}, status=400, checks=FAIL),
    S("08 Stock", "Negative stock is rejected (400)", "PUT", "/api/ingredients/{{ingredientId}}", token="chefToken",
      body={"name": "Freekeh {{runId}}", "unit": "kg", "stockQuantity": -5}, status=400, checks=FAIL),
    S("08 Stock", "Chef cannot delete (403)", "DELETE", "/api/ingredients/{{ingredientId}}", token="chefToken", status=403, checks=FAIL),
    S("08 Stock", "Delete ingredient used in a recipe (409)", "DELETE", "/api/ingredients/6", token="managerToken", status=409, checks=FAIL),
    S("08 Stock", "Delete supplier (ingredient stays, supplier set to null)", "DELETE", "/api/suppliers/{{supplierId}}", token="managerToken", checks=OK),
    S("08 Stock", "Ingredient now has no supplier", "GET", "/api/ingredients/{{ingredientId}}", token="chefToken", checks=OK + [("data.supplierId", "==", None)]),
    S("08 Stock", "Delete the test ingredient", "DELETE", "/api/ingredients/{{ingredientId}}", token="managerToken", checks=OK),

    # ---------------- Tables ----------------
    S("09 Tables", "Waiter lists big tables", "GET", "/api/tables?minSeats=6&sortBy=seats&sortDirection=desc", token="waiterToken",
      checks=OK + [("data.items.0.seats", "==", 10)]),
    S("09 Tables", "Filter out-of-service tables", "GET", "/api/tables?status=OutOfService", token="waiterToken",
      checks=OK + [("data.items", "every==", ("status", "OutOfService"))]),
    S("09 Tables", "Waiter cannot add tables (403)", "POST", "/api/tables", token="waiterToken", body={"number": 50, "seats": 2, "location": "Bar"},
      status=403, checks=FAIL),
    S("09 Tables", "Create table", "POST", "/api/tables", token="managerToken", body={"number": "{{tableNumber}}", "seats": 2, "location": "Bar"},
      status=201, checks=OK + [("data.status", "==", "Available")], captures={"tableId": "data.id"}),
    S("09 Tables", "Duplicate table number (409)", "POST", "/api/tables", token="managerToken", body={"number": 1, "seats": 2, "location": "Bar"},
      status=409, checks=FAIL),
    S("09 Tables", "Update table", "PUT", "/api/tables/{{tableId}}", token="managerToken",
      body={"number": "{{tableNumber}}", "seats": 3, "location": "Bar", "status": "Available"}, checks=OK + [("data.seats", "==", 3)]),
    S("09 Tables", "Delete table", "DELETE", "/api/tables/{{tableId}}", token="managerToken", checks=OK),

    # ---------------- Reservations ----------------
    S("10 Reservations", "Customer books for themselves", "POST", "/api/reservations", token="customerToken",
      body={"diningTableId": 5, "reservedFor": "{{futureA}}", "partySize": 3, "notes": "Window please"},
      status=201, checks=OK + [("data.customerId", "==", 1), ("data.status", "==", "Pending")], captures={"customerReservationId": "data.id"}),
    S("10 Reservations", "Customer sees only own reservations", "GET", "/api/reservations", token="customerToken",
      checks=OK + [("data.items", "every==", ("customerId", 1))]),
    S("10 Reservations", "Customer opens someone else's (404)", "GET", "/api/reservations/2", token="customerToken", status=404, checks=FAIL),
    S("10 Reservations", "Customer tries to confirm (403)", "PUT", "/api/reservations/{{customerReservationId}}", token="customerToken",
      body={"diningTableId": 5, "reservedFor": "{{futureA}}", "partySize": 3, "status": "Confirmed"}, status=403, checks=FAIL),
    S("10 Reservations", "Same table 30 minutes later (409)", "POST", "/api/reservations", token="waiterToken",
      body={"customerId": 4, "diningTableId": 5, "reservedFor": "{{futureA30}}", "partySize": 2}, status=409, checks=FAIL),
    S("10 Reservations", "Customer cancels", "PUT", "/api/reservations/{{customerReservationId}}", token="customerToken",
      body={"diningTableId": 5, "reservedFor": "{{futureA}}", "partySize": 3, "status": "Cancelled"}, checks=OK + [("data.status", "==", "Cancelled")]),
    S("10 Reservations", "Slot is free after the cancel", "POST", "/api/reservations", token="waiterToken",
      body={"customerId": 4, "diningTableId": 5, "reservedFor": "{{futureA30}}", "partySize": 2},
      status=201, checks=OK, captures={"staffReservationId": "data.id"}),
    S("10 Reservations", "Restoring the cancelled booking now overlaps (409)", "PUT", "/api/reservations/{{customerReservationId}}", token="managerToken",
      body={"diningTableId": 5, "reservedFor": "{{futureA}}", "partySize": 3, "status": "Confirmed"}, status=409, checks=FAIL),
    S("10 Reservations", "Staff must give customerId (400)", "POST", "/api/reservations", token="waiterToken",
      body={"diningTableId": 6, "reservedFor": "{{futureA}}", "partySize": 2}, status=400, checks=FAIL),
    S("10 Reservations", "Party bigger than table (400)", "POST", "/api/reservations", token="waiterToken",
      body={"customerId": 4, "diningTableId": 1, "reservedFor": "{{futureA}}", "partySize": 6}, status=400, checks=FAIL + [("message", "contains", "seats")]),
    S("10 Reservations", "Out-of-service table (400)", "POST", "/api/reservations", token="waiterToken",
      body={"customerId": 4, "diningTableId": 8, "reservedFor": "{{futureA}}", "partySize": 4}, status=400, checks=FAIL),
    S("10 Reservations", "Date in the past (400)", "POST", "/api/reservations", token="waiterToken",
      body={"customerId": 4, "diningTableId": 6, "reservedFor": "2020-01-01T18:00:00Z", "partySize": 2}, status=400, checks=FAIL),
    S("10 Reservations", "Filter by status and date range", "GET", "/api/reservations?status=Confirmed&from=2026-12-01&to=2027-12-31", token="managerToken",
      checks=OK + [("data.items", "every==", ("status", "Confirmed"))]),
    S("10 Reservations", "Manager deletes reservation", "DELETE", "/api/reservations/{{staffReservationId}}", token="managerToken", checks=OK),

    # ---------------- Orders ----------------
    S("11 Orders", "Waiter creates dine-in order", "POST", "/api/orders", token="waiterToken",
      body={"type": "DineIn", "diningTableId": 2, "customerId": "{{customerId}}", "notes": "Test order",
            "items": [{"menuItemId": 1, "quantity": 2}, {"menuItemId": 8, "quantity": 1, "notes": "Less sugar"}]},
      status=201, checks=OK + [("data.subtotal", "==", 34), ("data.tax", "==", 5.44), ("data.total", "==", 39.44),
                               ("data.status", "==", "Pending"), ("data.items", "len==", 2)],
      captures={"orderId": "data.id", "orderNumber": "data.orderNumber"}),
    S("11 Orders", "Table 2 is now Occupied", "GET", "/api/tables/2", token="waiterToken", checks=OK + [("data.status", "==", "Occupied")]),
    S("11 Orders", "Unavailable item (400)", "POST", "/api/orders", token="waiterToken",
      body={"type": "Takeaway", "items": [{"menuItemId": 10, "quantity": 1}]}, status=400, checks=FAIL + [("errors.0", "contains", "not available")]),
    S("11 Orders", "Dine-in without a table (400)", "POST", "/api/orders", token="waiterToken",
      body={"type": "DineIn", "items": [{"menuItemId": 1, "quantity": 1}]}, status=400, checks=FAIL),
    S("11 Orders", "Empty order (400)", "POST", "/api/orders", token="waiterToken", body={"type": "Takeaway", "items": []}, status=400, checks=FAIL),
    S("11 Orders", "More than 50 lines (400)", "POST", "/api/orders", token="waiterToken",
      body={"type": "Takeaway", "items": [{"menuItemId": 9, "quantity": 1}] * 51}, status=400, checks=FAIL),
    S("11 Orders", "Chef cannot create orders (403)", "POST", "/api/orders", token="chefToken",
      body={"type": "Takeaway", "items": [{"menuItemId": 1, "quantity": 1}]}, status=403, checks=FAIL),
    S("11 Orders", "Edit pending order", "PUT", "/api/orders/{{orderId}}", token="waiterToken",
      body={"type": "DineIn", "diningTableId": 2, "customerId": "{{customerId}}",
            "items": [{"menuItemId": 1, "quantity": 2}, {"menuItemId": 6, "quantity": 1}]},
      checks=OK + [("data.subtotal", "==", 62), ("data.total", "==", 71.92)]),
    S("11 Orders", "Chef cannot mark Served (403)", "PATCH", "/api/orders/{{orderId}}/status", token="chefToken", body={"status": "Served"},
      status=403, checks=FAIL),
    S("11 Orders", "Chef starts preparing", "PATCH", "/api/orders/{{orderId}}/status", token="chefToken", body={"status": "Preparing"},
      checks=OK + [("data.status", "==", "Preparing")]),
    S("11 Orders", "Edit after preparing started (400)", "PUT", "/api/orders/{{orderId}}", token="waiterToken",
      body={"type": "DineIn", "diningTableId": 2, "items": [{"menuItemId": 1, "quantity": 1}]}, status=400, checks=FAIL),
    S("11 Orders", "Skip a step: Preparing to Served (400)", "PATCH", "/api/orders/{{orderId}}/status", token="waiterToken", body={"status": "Served"},
      status=400, checks=FAIL),
    S("11 Orders", "Chef marks Ready", "PATCH", "/api/orders/{{orderId}}/status", token="chefToken", body={"status": "Ready"}, checks=OK),
    S("11 Orders", "Paid cannot be set by hand (400)", "PATCH", "/api/orders/{{orderId}}/status", token="waiterToken", body={"status": "Paid"},
      status=400, checks=FAIL),
    S("11 Orders", "Waiter serves", "PATCH", "/api/orders/{{orderId}}/status", token="waiterToken", body={"status": "Served"},
      checks=OK + [("data.status", "==", "Served")]),
    S("11 Orders", "Search by order number", "GET", "/api/orders?search={{orderNumber}}", token="managerToken", checks=OK + [("data.totalCount", "==", 1)]),
    S("11 Orders", "Filter by status, total and sort", "GET", "/api/orders?status=Paid&minTotal=100&sortBy=total&sortDirection=desc", token="managerToken",
      checks=OK + [("data.items", "every==", ("status", "Paid")), ("data.items.0.total", "==", 174)]),

    # ---------------- Payments ----------------
    S("12 Payments", "Waiter cannot take payment (403)", "POST", "/api/payments", token="waiterToken",
      body={"orderId": "{{orderId}}", "amount": 100, "method": "Cash"}, status=403, checks=FAIL),
    S("12 Payments", "Amount below total (400)", "POST", "/api/payments", token="cashierToken",
      body={"orderId": "{{orderId}}", "amount": 50, "method": "Cash"}, status=400, checks=FAIL),
    S("12 Payments", "Cashier takes cash payment", "POST", "/api/payments", token="cashierToken",
      body={"orderId": "{{orderId}}", "amount": 100, "method": "Cash"},
      status=201, checks=OK + [("data.orderTotal", "==", 71.92), ("data.changeDue", "==", 28.08), ("data.receivedByName", "==", "Nour Hamdan")],
      captures={"paymentId": "data.id"}),
    S("12 Payments", "Order is now Paid", "GET", "/api/orders/{{orderId}}", token="cashierToken",
      checks=OK + [("data.status", "==", "Paid"), ("data.isPaid", "==", True)]),
    S("12 Payments", "Table 2 is free again", "GET", "/api/tables/2", token="waiterToken", checks=OK + [("data.status", "==", "Available")]),
    S("12 Payments", "Loyalty points added (5 + 71)", "GET", "/api/customers/{{customerId}}", token="cashierToken",
      checks=OK + [("data.loyaltyPoints", "==", 76)]),
    S("12 Payments", "Pay the same order twice (409)", "POST", "/api/payments", token="cashierToken",
      body={"orderId": "{{orderId}}", "amount": 100, "method": "Card"}, status=409, checks=FAIL),
    S("12 Payments", "Delete a paid order (409)", "DELETE", "/api/orders/{{orderId}}", token="managerToken", status=409, checks=FAIL),
    S("12 Payments", "Filter payments by method", "GET", "/api/payments?method=Cash&sortBy=paidAt&sortDirection=desc", token="cashierToken",
      checks=OK + [("data.items", "every==", ("method", "Cash"))]),
    S("12 Payments", "Manager fixes the method", "PUT", "/api/payments/{{paymentId}}", token="managerToken", body={"method": "Card", "reference": "POS-1"},
      checks=OK + [("data.method", "==", "Card")]),
    S("12 Payments", "Cashier cannot refund (403)", "DELETE", "/api/payments/{{paymentId}}", token="cashierToken", status=403, checks=FAIL),
    S("12 Payments", "Admin refunds (delete payment)", "DELETE", "/api/payments/{{paymentId}}", token="adminToken", checks=OK),
    S("12 Payments", "Order is back to Served", "GET", "/api/orders/{{orderId}}", token="cashierToken", checks=OK + [("data.status", "==", "Served")]),
    S("12 Payments", "Refund makes table 2 busy again", "GET", "/api/tables/2", token="waiterToken", checks=OK + [("data.status", "==", "Occupied")]),
    S("12 Payments", "Points taken back", "GET", "/api/customers/{{customerId}}", token="cashierToken", checks=OK + [("data.loyaltyPoints", "==", 5)]),
    S("12 Payments", "Pay again by card", "POST", "/api/payments", token="cashierToken",
      body={"orderId": "{{orderId}}", "amount": 71.92, "method": "Card", "reference": "POS-2"}, status=201, checks=OK + [("data.changeDue", "==", 0)]),
    S("12 Payments", "Table 2 free after paying again", "GET", "/api/tables/2", token="waiterToken", checks=OK + [("data.status", "==", "Available")]),

    # ---------------- Cancel + delete flow ----------------
    S("13 Order Cancel", "Takeaway order", "POST", "/api/orders", token="cashierToken",
      body={"type": "Takeaway", "items": [{"menuItemId": 9, "quantity": 3}]}, status=201, checks=OK + [("data.total", "==", 27.84)],
      captures={"orderId2": "data.id"}),
    S("13 Order Cancel", "Cancel it", "PATCH", "/api/orders/{{orderId2}}/status", token="cashierToken", body={"status": "Cancelled"}, checks=OK),
    S("13 Order Cancel", "Cancelled order cannot be paid (400)", "POST", "/api/payments", token="cashierToken",
      body={"orderId": "{{orderId2}}", "amount": 30, "method": "Cash"}, status=400, checks=FAIL),
    S("13 Order Cancel", "Delete cancelled order", "DELETE", "/api/orders/{{orderId2}}", token="managerToken", checks=OK),

    # ---------------- Errors and clean up ----------------
    S("14 Errors", "Unknown route returns standard 404", "GET", "/api/nothing-here", status=404, checks=FAIL),
    S("14 Errors", "Broken JSON (400)", "POST", "/api/categories", token="managerToken", raw='{"name": ', status=400, checks=FAIL),
    S("14 Errors", "Wrong id type (404)", "GET", "/api/categories/abc", status=404, checks=FAIL),
    S("14 Errors", "Fake token (401)", "GET", "/api/orders", token="fakeToken", status=401, checks=FAIL),
    S("14 Errors", "Delete test menu item", "DELETE", "/api/menu-items/{{menuItemId}}", token="managerToken", checks=OK),
    S("14 Errors", "Delete test category", "DELETE", "/api/categories/{{categoryId}}", token="managerToken", checks=OK),
]

NUMERIC_VARS = ["userId", "categoryId", "menuItemId", "supplierId", "ingredientId", "tableId", "tableNumber",
                "customerId", "orderId", "orderId2", "roleId", "employeeId", "customerReservationId", "staffReservationId", "paymentId"]


# ---------------------------------------------------------------- helpers
def subst(value, vars):
    if isinstance(value, str):
        out = value
        for k, v in vars.items():
            out = out.replace("{{" + k + "}}", str(v))
        if value.startswith("{{") and value.endswith("}}") and value[2:-2] in NUMERIC_VARS and out.lstrip("-").isdigit():
            return int(out)
        return out
    if isinstance(value, list):
        return [subst(v, vars) for v in value]
    if isinstance(value, tuple):
        return tuple(subst(v, vars) for v in value)
    if isinstance(value, dict):
        return {k: subst(v, vars) for k, v in value.items()}
    return value


def get_path(obj, path):
    for part in path.split("."):
        if isinstance(obj, list):
            obj = obj[int(part)] if part.isdigit() and int(part) < len(obj) else None
        elif isinstance(obj, dict):
            obj = obj.get(part)
        else:
            return None
    return obj


def check(obj, path, op, value):
    actual = get_path(obj, path)
    if op == "==":
        if isinstance(value, (int, float)) and not isinstance(value, bool) and isinstance(actual, (int, float)) and not isinstance(actual, bool):
            return abs(actual - value) < 0.001, actual
        return actual == value, actual
    if op == ">=":
        return actual is not None and actual >= value, actual
    if op == "<=":
        return actual is not None and actual <= value, actual
    if op == "contains":
        return actual is not None and value in str(actual), actual
    if op == "len>=":
        return actual is not None and len(actual) >= value, len(actual or [])
    if op == "len==":
        return actual is not None and len(actual) == value, len(actual or [])
    if op == "every==":
        field, expected = value
        return actual is not None and all(i.get(field) == expected for i in actual), [i.get(field) for i in (actual or [])]
    raise ValueError(op)


def initial_vars():
    run = str(int(time.time()))
    future = (dt.datetime.now(dt.timezone.utc) + dt.timedelta(days=40 + int(run) % 200)).replace(hour=17, minute=0, second=0, microsecond=0)
    return {"runId": run, "newPhone": "056" + run[-7:], "walkinPhone": "057" + run[-7:],
            "tableNumber": 100 + int(run) % 800,
            "futureA": future.strftime("%Y-%m-%dT%H:%M:%SZ"),
            "futureA30": (future + dt.timedelta(minutes=30)).strftime("%Y-%m-%dT%H:%M:%SZ"),
            "fakeToken": "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiIxIn0.not-a-real-signature"}


# ---------------------------------------------------------------- runner
def run(results_path):
    vars = initial_vars()
    results, passed = [], 0
    for i, s in enumerate(STEPS, 1):
        url = BASE + subst(s["path"], vars).replace(" ", "%20")
        data = None
        headers = {"Accept": "application/json"}
        if s["raw"] is not None:
            data = s["raw"].encode()
            headers["Content-Type"] = "application/json"
        elif s["body"] is not None:
            data = json.dumps(subst(s["body"], vars)).encode()
            headers["Content-Type"] = "application/json"
        if s["token"]:
            headers["Authorization"] = "Bearer " + str(vars.get(s["token"], ""))
        req = urllib.request.Request(url, data=data, headers=headers, method=s["method"])
        t0 = time.time()
        try:
            with urllib.request.urlopen(req) as r:
                code, text = r.status, r.read().decode()
        except urllib.error.HTTPError as e:
            code, text = e.code, e.read().decode()
        ms = int((time.time() - t0) * 1000)
        try:
            body = json.loads(text) if text else {}
        except json.JSONDecodeError:
            body = {"_raw": text[:300]}
        problems = []
        if code != s["status"]:
            problems.append(f"status {code}, expected {s['status']}")
        for (path, op, value) in s["checks"]:
            ok, actual = check(body, path, op, subst(value, vars))
            if not ok:
                problems.append(f"{path} {op} {value!r} failed (got {actual!r})")
        for var, path in s["captures"].items():
            v = get_path(body, path)
            if v is not None:
                vars[var] = v
        ok = not problems
        passed += ok
        results.append({"n": i, "folder": s["folder"], "name": s["name"], "method": s["method"],
                        "path": subst(s["path"], vars), "expected": s["status"], "status": code, "ms": ms, "ok": ok,
                        "problems": problems, "message": body.get("message") if isinstance(body, dict) else None})
        print(f"{'PASS' if ok else 'FAIL'} {i:3d} [{code}] {s['folder']} / {s['name']}" + ("" if ok else "  <-- " + "; ".join(problems)))
        if not ok and isinstance(body, dict):
            print("      ", json.dumps(body)[:400])
    print(f"\n{passed}/{len(STEPS)} passed")
    with open(results_path, "w", encoding="utf-8") as f:
        json.dump({"base": BASE, "when": dt.datetime.now().isoformat(timespec="seconds"), "passed": passed,
                   "total": len(STEPS), "results": results}, f, indent=2)
    return passed == len(STEPS)


# ---------------------------------------------------------------- postman export
def _acc(path):
    return "json" + "".join(f"[{p}]" if p.isdigit() else f"[{json.dumps(p)}]" for p in path.split("."))


def _pv(x):
    if isinstance(x, str) and "{{" in x:
        return f"pm.variables.replaceIn({json.dumps(x)})"
    return json.dumps(x)


def js_check(path, op, value):
    acc = _acc(path)
    label = f"{path} {op} {value}".replace('"', "'")
    if op == "==":
        if isinstance(value, (int, float)) and not isinstance(value, bool):
            return f'pm.test("{label}", () => pm.expect({acc}).to.be.closeTo({value}, 0.001));'
        return f'pm.test("{label}", () => pm.expect({acc}).to.eql({_pv(value)}));'
    if op == ">=":
        return f'pm.test("{label}", () => pm.expect({acc}).to.be.at.least({value}));'
    if op == "<=":
        return f'pm.test("{label}", () => pm.expect({acc}).to.be.at.most({value}));'
    if op == "contains":
        return f'pm.test("{label}", () => pm.expect(String({acc})).to.include({_pv(value)}));'
    if op == "len>=":
        return f'pm.test("{label}", () => pm.expect({acc}.length).to.be.at.least({value}));'
    if op == "len==":
        return f'pm.test("{label}", () => pm.expect({acc}.length).to.eql({value}));'
    if op == "every==":
        field, expected = value
        return f'pm.test("every {field} == {expected}", () => {acc}.forEach(i => pm.expect(i[{json.dumps(field)}]).to.eql({json.dumps(expected)})));'
    raise ValueError(op)


def postman(out_path):
    folders = {}
    for s in STEPS:
        exec_lines = [f'pm.test("Status is {s["status"]}", () => pm.response.to.have.status({s["status"]}));',
                      "const json = pm.response.json();"]
        exec_lines += [js_check(*c) for c in s["checks"]]
        for var, path in s["captures"].items():
            acc = _acc(path)
            exec_lines.append(f'if ({acc} !== undefined && {acc} !== null) pm.collectionVariables.set("{var}", {acc});')
        headers = []
        if s["body"] is not None or s["raw"] is not None:
            headers.append({"key": "Content-Type", "value": "application/json"})
        if s["token"]:
            headers.append({"key": "Authorization", "value": "Bearer {{" + s["token"] + "}}"})
        path = s["path"]
        p, _, q = path.partition("?")
        url = {"raw": "{{baseUrl}}" + path, "host": ["{{baseUrl}}"], "path": p.strip("/").split("/")}
        if q:
            url["query"] = [{"key": kv.split("=", 1)[0], "value": kv.split("=", 1)[1] if "=" in kv else ""} for kv in q.split("&")]
        item = {"name": s["name"], "event": [{"listen": "test", "script": {"type": "text/javascript", "exec": exec_lines}}],
                "request": {"method": s["method"], "header": headers, "url": url}}
        if s["raw"] is not None:
            item["request"]["body"] = {"mode": "raw", "raw": s["raw"], "options": {"raw": {"language": "json"}}}
        elif s["body"] is not None:
            body = json.dumps(s["body"], indent=2)
            for k in NUMERIC_VARS:  # numeric placeholders must not be quoted
                body = body.replace('"{{' + k + '}}"', "{{" + k + "}}")
            item["request"]["body"] = {"mode": "raw", "raw": body, "options": {"raw": {"language": "json"}}}
        folders.setdefault(s["folder"], []).append(item)

    prerequest = [
        "// New unique values for each full run (emails, phones, table number, future reservation times).",
        "if (!pm.collectionVariables.get('runId') || pm.info.requestName === 'Login as Admin') {",
        "  const run = Math.floor(Date.now() / 1000).toString();",
        "  pm.collectionVariables.set('runId', run);",
        "  pm.collectionVariables.set('newPhone', '056' + run.slice(-7));",
        "  pm.collectionVariables.set('walkinPhone', '057' + run.slice(-7));",
        "  pm.collectionVariables.set('tableNumber', 100 + (parseInt(run) % 800));",
        "  const d = new Date(); d.setUTCDate(d.getUTCDate() + 40 + (parseInt(run) % 200)); d.setUTCHours(17, 0, 0, 0);",
        "  pm.collectionVariables.set('futureA', d.toISOString().replace('.000Z', 'Z'));",
        "  pm.collectionVariables.set('futureA30', new Date(d.getTime() + 30 * 60000).toISOString().replace('.000Z', 'Z'));",
        "}",
    ]
    collection = {
        "info": {"name": "Restaurant Management API",
                 "description": "Every endpoint of the Restaurant Management API, with tests. Start the API first, then use Run collection. "
                                "Folders run in order: the logins in 01 Auth save the tokens that the other folders use. "
                                "baseUrl is http://localhost:5149 (change it in the collection variables if your port differs).",
                 "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"},
        "event": [{"listen": "prerequest", "script": {"type": "text/javascript", "exec": prerequest}}],
        "variable": [{"key": "baseUrl", "value": BASE},
                     {"key": "fakeToken", "value": "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiIxIn0.not-a-real-signature"}],
        "item": [{"name": f, "item": items} for f, items in folders.items()],
    }
    with open(out_path, "w", encoding="utf-8") as f:
        json.dump(collection, f, indent=2)
    print(f"wrote {out_path}: {len(STEPS)} requests in {len(folders)} folders")


if __name__ == "__main__":
    if len(sys.argv) > 1 and sys.argv[1] == "postman":
        postman(sys.argv[2] if len(sys.argv) > 2 else "RestaurantManagement.postman_collection.json")
    else:
        sys.exit(0 if run(sys.argv[2] if len(sys.argv) > 2 else "test-results.json") else 1)
