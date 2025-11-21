using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Orders.Server.Persistence;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOrderDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = GetConnectionString(configuration, "OrdersDatabase");

        services.AddSingleton<DbConnection, SqliteConnection>(serviceProvider =>
        {
            var connection = new SqliteConnection(connectionString);
            connection.Open();
            return connection;
        });

        services.AddDbContext<OrdersContext>((serviceProvider, options) =>
        {
            IWebHostEnvironment environment = serviceProvider.GetRequiredService<IWebHostEnvironment>();
            if (environment.IsDevelopment())
            {
                var connection = serviceProvider.GetRequiredService<DbConnection>();
                options.UseSqlite(connection);
            }
            else
            {
                options.UseSqlite(connectionString);
            }
        });

        return services;
    }

    private static string GetConnectionString(IConfiguration configuration, string name)
    {
        return configuration.GetConnectionString(name)
            ?? throw new InvalidOperationException($"Connection string '{name}' not found.");
    }
}
