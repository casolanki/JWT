# JWT Authentication with Refresh Tokens (learning project)

A small but realistic ASP.NET Core + React project for learning JWT access tokens,
refresh-token rotation, replay detection and CSRF protection.

> **Not production-ready.** It is built for learning. Remaining production concerns are
> listed in the final milestone.

## Prerequisites

| Tool | Version used |
|------|--------------|
| .NET SDK | 10.0.x |
| Node.js | 22.x |
| dotnet-ef | 10.x (`dotnet tool install -g dotnet-ef`) |
| VS Code + C# Dev Kit extension | latest |

Trust the HTTPS development certificate once (Secure cookies require HTTPS):

```powershell
dotnet dev-certs https --trust
```

## Layout

```
JWT/
├── JwtAuthDemo.slnx
├── backend/JwtAuth.Api/
│   ├── Configuration/        strongly-typed options (JWT, refresh token, cookie)   [M2+]
│   ├── Controllers/          HTTP endpoints
│   ├── Data/                 AppDbContext
│   ├── Migrations/           EF Core migrations (generated)
│   ├── DTOs/                 request/response contracts                             [M2+]
│   ├── Entities/             User, RefreshToken (Employee in M3)
│   └── Services/             password hashing, token creation, refresh logic        [M2+]
└── frontend/                 React + TypeScript                                     [M7]
```

## Running the backend

```powershell
cd backend\JwtAuth.Api
dotnet ef database update      # creates jwtauth.db from the migrations
dotnet run --launch-profile https
```

Open <https://localhost:7244/swagger>. Or debug in VS Code: open `Program.cs`, press **F5**, choose **C#**, then the **https** launch profile.

### Resetting the database

```powershell
cd backend\JwtAuth.Api
Remove-Item jwtauth.db*
dotnet ef database update
```

## Milestone progress

- [x] **M1** – Project foundation, entities, EF Core + SQLite, migrations, Swagger
- [ ] M2 – Registration, login, password hashing, JWT access token
- [ ] M3 – Employee API, `[Authorize]`, 401 vs 403
- [ ] M4 – Refresh tokens: hashed storage, HttpOnly cookie, rotation in a transaction
- [ ] M5 – Replay detection, family revocation, concurrency protection
- [ ] M6 – Logout and anti-forgery (CSRF) protection
- [ ] M7 – React frontend with silent refresh
- [ ] M8 – Full testing guide and production considerations
