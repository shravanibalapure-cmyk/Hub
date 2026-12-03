using Hub.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Hub.Application.Tests;

public class MigrationTests
{
    [Fact]
    public async Task Migrations_ApplyCleanlyOnFreshDatabase()
    {
        await using var conn = new SqliteConnection("Data Source=:memory:");
        await conn.OpenAsync();
        var options = new DbContextOptionsBuilder<HubDbContext>().UseSqlite(conn).Options;

        await using var db = new HubDbContext(options);
        await db.Database.MigrateAsync();

        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
    }
}
