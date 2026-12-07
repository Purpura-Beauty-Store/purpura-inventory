using Microsoft.EntityFrameworkCore;
using purpura_inventory.Infrastructure.Persistence;

namespace purpura_inventory.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInventoryServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContextPool<InventoryContext>((sp, options) => options.UseSqlServer(
            configuration.GetConnectionString("DefaultConnection")));

        return services;
    }
}