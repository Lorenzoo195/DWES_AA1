using C3.Core.Interfaces;
using C3.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace C3.Infrastructure.Extensions;

public static class ServiceExtension
{
    public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services, string connectionString)
    {
        services.AddScoped<IPrendaRepository>(provider => new PrendaRepository(connectionString));
        services.AddScoped<IClienteRepository>(provider => new ClienteRepository(connectionString));
        services.AddScoped<IPedidoRepository>(provider => new PedidoRepository(connectionString));
        services.AddScoped<IEnvioRepository>(provider => new EnvioRepository(connectionString));
        services.AddScoped<ILineaPedidoRepository>(provider => new LineaPedidoRepository(connectionString));

        return services;
    }
}
