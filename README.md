# Task 10: User Panel

## How to run the application
1. Set up the connection string in `appsettings.json`.
2. Run `dotnet ef database update`.
3. Run `dotnet run` or start via IDE.

## How to create a test user
Go to `/Account/Register` (or click "Register" in the navigation bar) and provide an email and a password (at least 8 characters).

## How to log in as Admin
An admin user is seeded into the database automatically.
- **Email:** admin@test.com
- **Password:** admin123

## Where password hashing code is
Password hashing is located in `Controllers/AccountController.cs` (during registration and login) and `Data/AppDbContext.cs` (for the seeded admin user), using `BCrypt.Net.BCrypt.HashPassword` and `BCrypt.Net.BCrypt.Verify`.

## Where authentication is configured
Authentication is configured in `Program.cs` using `.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(...)`.

## Which actions are protected with `[Authorize]`
- The entire `DashboardController` (`/Dashboard`) is protected with `[Authorize]` (only logged-in users).
- The entire `AdminController` (`/Admin`) is protected with `[Authorize(Roles = "Admin")]` (only Admin role users).

## Questions

1. **Why must passwords not be stored as plain text?**
   If the database leaks, attackers instantly have all users' passwords, which they can use across other services.

2. **Why is raw SHA-256 not a good choice for passwords?**
   It's a fast hashing algorithm, making it vulnerable to brute-force and rainbow table attacks.

3. **Why do we use salt?**
   To prevent rainbow table attacks. It ensures that two users with the same password have different hashes.

4. **What is the difference between salt and pepper?**
   Salt is unique per user and stored in the database alongside the hash. Pepper is a secret added to the password before hashing and is stored separately (e.g., in configuration or environment variables), not in the database.

5. **What is the difference between authentication and authorization?**
   Authentication checks *who* the user is (verifying identity). Authorization checks *what* the user is allowed to do (permissions).

6. **Why is hiding a link in a view not enough as security?**
   Because a user can still type the direct URL into the browser or send an HTTP request to the endpoint.

7. **Why can a "there is no such user" login message be a problem?**
   It allows attackers to enumerate registered emails/usernames, which can be used for phishing or targeted brute-force attacks.
