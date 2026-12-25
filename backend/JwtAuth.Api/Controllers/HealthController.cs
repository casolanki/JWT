using JwtAuth.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JwtAuth.Api.Controllers;

// Milestone 1 smoke test: proves the API runs and can reach the SQLite database.
[ApiController]
[Route("api/[controller]")]
public class HealthController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var canConnect = await db.Database.CanConnectAsync(ct);
        var pendingMigrations = (await db.Database.GetPendingMigrationsAsync(ct)).ToList();
        var schemaReady = canConnect && pendingMigrations.Count == 0;

        return Ok(new
        {
            status = schemaReady ? "Healthy" : "Unhealthy",
            database = canConnect ? "Connected" : "Database file not found - run 'dotnet ef database update'",
            pendingMigrations,
            users = schemaReady ? await db.Users.CountAsync(ct) : 0,
            refreshTokens = schemaReady ? await db.RefreshTokens.CountAsync(ct) : 0,
            serverTimeUtc = DateTime.UtcNow
        });
    }
}
