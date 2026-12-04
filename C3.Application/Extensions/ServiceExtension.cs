using System.Reflection;
using C3.Application.Interfaces;
using C3.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace C3.Application.Extensions;

public static class ServiceExtension
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        services.AddScoped<IPrendaService, PrendaService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IPedidoService, PedidoService>();
        services.AddScoped<IEnvioService, EnvioService>();
        services.AddScoped<ILineaPedidoService, LineaPedidoService>();

        return services;
    }
}
