# Project: Practical JWT Authentication with Refresh Tokens

Act as a Senior ASP.NET Core Security Architect and .NET Full-Stack Developer. Help me build a small but realistic authentication project so I can understand JWT authentication and refresh-token security through hands-on implementation.

## 1. Technology Stack

Build the project using:

**Backend**
- ASP.NET Core Web API (.NET 8 or later; use the installed SDK version if possible).
- Entity Framework Core.
- SQLite database for local development.
- JWT Bearer Authentication.
- C#.

**Frontend**
- React.
- TypeScript.
- Axios or Fetch API.
- Simple UI for registration, login, dashboard and logout.

**Development Environment**
- Visual Studio Code.
- GitHub Copilot.
- SQLite database stored locally.
- Swagger for API testing.

Do not introduce OAuth 2.0, OpenID Connect, IdentityServer or external identity providers. This project must use custom JWT authentication implemented in our own ASP.NET Core API.

## 2. Project Architecture

Create a simple architecture with these components:

React Frontend → ASP.NET Core Web API → Authentication Services → SQLite Database.

Separate the backend into sensible folders:

- Controllers
- Entities
- DTOs
- Data
- Services
- Configuration
- Middleware (only if required)

Avoid unnecessary enterprise-level abstraction. Keep the implementation understandable and easy to debug.

## 3. Authentication Requirements

Implement the following functionality:

1. User registration.
2. User login using email and password.
3. Secure password hashing using an appropriate password-hashing algorithm.
4. Generate a JWT access token after successful login.
5. Generate a cryptographically secure random refresh token.
6. Configure access-token expiry to 5 minutes for learning purposes.
7. Configure refresh-token expiry to 7 days for learning purposes.
8. Validate JWT signature, issuer, audience and expiry.
9. Protect an Employee API using `[Authorize]`.
10. Return 401 for unauthenticated or invalid-token requests.
11. Return 403 when the authenticated user lacks the required permission.

Create a simple Employee API with GET, POST, PUT and DELETE operations to test authorization.

## 4. Refresh Token Implementation

Implement the complete refresh-token lifecycle.

### Login

When a user logs in successfully:

- Generate an access token.
- Generate a refresh token.
- Store only the HASH of the refresh token in SQLite.
- Return the access token in the response body.
- Send the raw refresh token to the browser using an HttpOnly, Secure cookie.
- Explain why the raw refresh token should not be stored in the database.

### Refresh API

Create:

POST /api/auth/refresh

When the access token expires:

- React should call the refresh endpoint.
- Browser should automatically send the refresh-token cookie.
- Backend should hash the presented refresh token.
- Find the matching token record in SQLite.
- Validate that the token exists, has not expired and has not been revoked.
- Generate a new access token and a new refresh token.
- Revoke the old refresh token.
- Save the new refresh token hash.
- Return the new access token.
- Set the new refresh token cookie.

Implement refresh-token rotation.

### Logout API

Create:

POST /api/auth/logout

- Revoke the current refresh token.
- Clear the refresh-token cookie.
- Explain why an already-issued JWT access token may remain valid until expiry.
- Explain how a short access-token lifetime limits this exposure.

## 5. Database Entity Design

Create a RefreshToken entity with the following properties:

- Id
- UserId
- User (navigation property)
- TokenHash
- CreatedAtUtc
- ExpiresAtUtc
- RevokedAtUtc
- ReplacedByTokenHash
- FamilyId

The User property must be a proper EF Core navigation property.

Configure the relationship between User and RefreshToken:

- One User can have multiple refresh tokens.
- One RefreshToken belongs to one User.
- Configure the foreign key.
- Add a unique index on TokenHash.
- Add useful indexes for UserId and FamilyId.

Use EF Core migrations to create the SQLite database.

Explain the purpose of every important property.

## 6. Production-Level Security Scenarios

Implement and demonstrate the following scenarios.

### Scenario A: What if someone steals a refresh token?

Explain how an attacker might use a stolen refresh token.

Implement these protections:

- Store only token hashes in the database.
- Use cryptographically secure random token generation.
- Use HttpOnly and Secure cookies.
- Rotate refresh tokens after successful use.
- Validate expiry and revocation status.
- Detect reuse of an already-rotated token.

Explain clearly that HttpOnly reduces JavaScript access to the cookie but does not eliminate all XSS-related risks.

### Scenario B: Refresh Token Replay Detection

Example:

1. User logs in and receives Refresh Token A.
2. User refreshes successfully.
3. Backend revokes Token A and issues Token B.
4. Someone tries to reuse Token A.

Expected behaviour:

- Detect that Token A was previously rotated/revoked.
- Treat reuse as a possible token theft or replay attack.
- Revoke all active refresh tokens belonging to that token family.
- Require the user to log in again.

Implement this logic and explain it step by step.

### Scenario C: Session Family Revocation

Use FamilyId to group refresh tokens belonging to the same login session.

For example:

Login → Token A → Token B → Token C.

All three tokens belong to the same family.

If a previously rotated token is reused, revoke all active tokens in that family.

Do not revoke unrelated sessions belonging to the same user unless explicitly required by the scenario.

### Scenario D: Database Transactions

Implement refresh-token rotation using a database transaction.

The following operations must succeed or fail together:

- Validate the existing token.
- Revoke the old token.
- Create the new refresh-token record.
- Save all changes.

Explain why a transaction is required and what could happen without one.

### Scenario E: Concurrency Protection

Handle two simultaneous refresh requests using the same refresh token.

Example:

- Request 1 presents Token A.
- Request 2 presents Token A almost simultaneously.

Prevent both requests from successfully issuing independent replacement tokens.

Use an appropriate SQLite-compatible concurrency strategy, such as an atomic conditional database update, transaction and/or concurrency mechanism.

Explain SQLite's locking behaviour and how the implementation differs from SQL Server or other production databases.

Ensure that a concurrent request cannot accidentally create a valid parallel token chain.

### Scenario F: Secure Cookie and CSRF Protection

Configure refresh-token cookies with:

- HttpOnly = true
- Secure = true
- Appropriate SameSite setting.
- Restricted cookie Path where practical.

Implement anti-forgery protection for cookie-authenticated refresh and logout operations.

Explain:

- Why the refresh-token cookie is automatically sent by the browser.
- Why this creates a CSRF consideration.
- Why the JWT access token in an Authorization Bearer header is different.
- How React obtains and sends the anti-forgery request token.
- Why the anti-forgery token is not the same as the JWT access token or refresh token.

Use an appropriate ASP.NET Core anti-forgery implementation. Do not assume CORS alone protects against CSRF.

## 7. React Frontend Requirements

Create a simple React application with:

- Registration page.
- Login page.
- Protected dashboard.
- Employee list page.
- Logout button.

Implement the following:

1. Keep the access token in React memory for this learning project.
2. Do not store refresh tokens in localStorage or sessionStorage.
3. Send the access token in the Authorization Bearer header when calling protected APIs.
4. Use `withCredentials: true` for cookie-based refresh requests.
5. Handle access-token expiry.
6. When a protected API returns 401, attempt refresh once.
7. Update the in-memory access token.
8. Retry the original API request once.
9. If refresh fails, clear the access token and redirect to login.
10. Avoid infinite refresh loops.

Implement the anti-forgery request-token handling required by the backend.

## 8. Debugging and Learning Requirements

This is extremely important.

Do not simply generate the complete project and leave me with code.

I want to understand the implementation practically.

Build the project in small milestones.

For every milestone:

1. Explain what we are building.
2. Explain why it is required.
3. Show the files being created or modified.
4. Explain the important code blocks.
5. Explain the execution flow.
6. Tell me where to put breakpoints in VS Code.
7. Tell me which API endpoint to call.
8. Explain what I should observe in Swagger, React and SQLite.
9. Provide expected results.
10. Give me a small exercise to perform before moving to the next milestone.

Wait for me to confirm that each milestone works before continuing.

## 9. Required Practical Debugging Scenarios

Create a testing guide for these scenarios:

1. Login successfully and inspect the access token.
2. Inspect the refresh-token cookie in browser developer tools.
3. Verify that the raw refresh token is not stored in SQLite.
4. Call a protected Employee API with a valid access token.
5. Wait for the access token to expire and call the Employee API again.
6. Refresh successfully without entering credentials again.
7. Try refreshing with an expired refresh token.
8. Try refreshing with a revoked refresh token.
9. Reuse an old rotated refresh token and observe replay detection.
10. Send two simultaneous refresh requests using the same token.
11. Logout and verify refresh-token revocation.
12. Try accessing a protected API without an access token.
13. Try accessing a protected API with an invalid access token.

For each scenario, explain the expected HTTP status code and database changes.

## 10. Important Implementation Rules

- Use clean, readable C# code.
- Follow ASP.NET Core best practices.
- Never hardcode JWT secrets in source code.
- Use development configuration or user secrets for local secrets.
- Use UTC timestamps.
- Do not store raw refresh tokens in SQLite.
- Do not log access tokens, refresh tokens or passwords.
- Use database transactions and appropriate concurrency controls.
- Include proper error handling.
- Avoid exposing sensitive internal authentication details in API responses.
- Explain any security trade-offs.
- Make the code compile and run.
- Use compatible package versions.
- Include migration and database setup instructions.
- Include a README with complete execution instructions.

Do not claim the project is production-ready simply because these features are implemented. Clearly identify remaining production considerations, including HTTPS, key management, rate limiting, monitoring, account/session management and deployment-specific cookie configuration.

## 11. Start Implementation

Before writing code:

1. Check my installed .NET SDK and Node.js versions.
2. Propose the solution and folder structure.
3. Explain the authentication flow with a simple diagram.
4. List the implementation milestones.
5. Identify any important security design decisions.

Then implement only Milestone 1 and wait for my confirmation before moving to Milestone 2.

My objective is to be able to explain and debug the complete JWT access-token and refresh-token lifecycle independently, not just copy and paste code.