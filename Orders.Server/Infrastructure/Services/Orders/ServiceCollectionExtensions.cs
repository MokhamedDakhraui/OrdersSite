using Orders.Server.Persistence.Repositories;

namespace Orders.Server.Infrastructure.Services.Orders;


public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOrderServices(this IServiceCollection services)
    {
        services.AddScoped<IOrdersRepository, OrdersRepository>();
        services.AddScoped<IOrdersService, OrdersService>();

        return services;
    }
}
