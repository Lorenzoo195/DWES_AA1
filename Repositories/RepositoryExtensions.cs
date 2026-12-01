namespace Repositories;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services, string connectionString)
    {
        services.AddScoped<IPrendaRepository>(_ => new PrendaRepository(connectionString));
        services.AddScoped<IClienteRepository>(_ => new ClienteRepository(connectionString));
        services.AddScoped<IPedidoRepository>(_ => new PedidoRepository(connectionString));
        services.AddScoped<IEnvioRepository>(_ => new EnvioRepository(connectionString));
        services.AddScoped<ILineaPedidoRepository>(_ => new LineaPedidoRepository(connectionString));

        return services;
    }
}
