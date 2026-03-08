using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace MeuProjeto.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await ApplyMigrationsWithRetryAsync(context);

        // Seed data is handled in OnModelCreating via HasData for a predictable baseline.
    }

    private static async Task ApplyMigrationsWithRetryAsync(AppDbContext context)
    {
        const int maxAttempts = 10;
        var delay = TimeSpan.FromSeconds(3);

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                // If database already has Identity tables, assume schema is present (avoid conflicts).
                if (await TableExistsAsync(context, "AspNetRoles"))
                {
                    return;
                }

                await context.Database.MigrateAsync();
                return;
            }
            catch (Npgsql.PostgresException ex) when (ex.SqlState == "57P03")
            {
                if (attempt == maxAttempts)
                {
                    throw;
                }

                await Task.Delay(delay);
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds + 2, 10));
            }
            catch (Npgsql.NpgsqlException)
            {
                if (attempt == maxAttempts)
                {
                    throw;
                }

                await Task.Delay(delay);
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds + 2, 10));
            }
            catch (InvalidOperationException)
            {
                if (attempt == maxAttempts)
                {
                    throw;
                }

                await Task.Delay(delay);
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds + 2, 10));
            }
        }
    }

    private static async Task<bool> TableExistsAsync(AppDbContext context, string tableName)
    {
        var connection = (NpgsqlConnection)context.Database.GetDbConnection();
        var shouldClose = connection.State != System.Data.ConnectionState.Open;
        if (shouldClose)
        {
            await context.Database.OpenConnectionAsync();
        }

        await using var command = new NpgsqlCommand(
            "SELECT EXISTS (SELECT 1 FROM information_schema.tables WHERE table_schema = 'public' AND table_name = @name);",
            connection);
        command.Parameters.AddWithValue("name", tableName);

        var result = await command.ExecuteScalarAsync();
        if (shouldClose)
        {
            await context.Database.CloseConnectionAsync();
        }
        return result is bool exists && exists;
    }
}
