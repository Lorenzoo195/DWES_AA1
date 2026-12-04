using AutoMapper;
using C3.Application.Interfaces;
using C3.Core.DTOs;
using C3.Core.Entities;
using C3.Core.Interfaces;

namespace C3.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ILineaPedidoRepository _lineaRepository;
    private readonly IEnvioRepository _envioRepository;
    private readonly IMapper _mapper;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        ILineaPedidoRepository lineaRepository,
        IEnvioRepository envioRepository,
        IMapper mapper)
    {
        _pedidoRepository = pedidoRepository;
        _lineaRepository = lineaRepository;
        _envioRepository = envioRepository;
        _mapper = mapper;
    }

    public async Task<List<Pedido>> GetAllAsync(PedidoFilters filter)
    {
        var pedidos = await _pedidoRepository.GetAllAsync();

        if (filter.Pagado.HasValue)
        {
            pedidos = pedidos.Where(p => p.Pagado == filter.Pagado.Value).ToList();
        }

        if (filter.MasRecientesPrimero.HasValue)
        {
            pedidos = filter.MasRecientesPrimero.Value
                ? pedidos.OrderByDescending(p => p.Fecha).ToList()
                : pedidos.OrderBy(p => p.Fecha).ToList();
        }

        return pedidos;
    }

    public async Task<Pedido> GetByIdAsync(int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            throw new KeyNotFoundException($"No se encontró el pedido con ID {id}.");
        }
        return pedido;
    }

    public async Task<Pedido> CreateAsync(CreatePedidoDto dto)
    {
        var nuevoPedido = _mapper.Map<Pedido>(dto);
        await _pedidoRepository.AddAsync(nuevoPedido);
        return nuevoPedido;
    }

    public async Task UpdateAsync(int id, CreatePedidoDto dto)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            throw new KeyNotFoundException($"No se encontró el pedido con ID {id}.");
        }

        _mapper.Map(dto, pedido);
        await _pedidoRepository.UpdateAsync(pedido);
    }

    public async Task DeleteAsync(int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            throw new KeyNotFoundException($"No se encontró el pedido con ID {id}.");
        }

        await _pedidoRepository.DeleteAsync(id);
    }

    public async Task<List<LineaPedido>> GetLineasByPedidoAsync(int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            throw new KeyNotFoundException($"No se encontró el pedido con ID {id}.");
        }

        return await _lineaRepository.GetByPedidoIdAsync(id);
    }

    public async Task<List<Envio>> GetEnviosByPedidoAsync(int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            throw new KeyNotFoundException($"No se encontró el pedido con ID {id}.");
        }

        return await _envioRepository.GetByPedidoIdAsync(id);
    }

    public async Task<object> GetEstadisticasAsync()
    {
        var pedidos = await _pedidoRepository.GetAllAsync();
        bool hayDatos = pedidos.Any();

        return new
        {
            TotalPedidos = pedidos.Count,
            FacturacionTotal = pedidos.Sum(p => p.Total),
            ImporteMedio = hayDatos ? Math.Round(pedidos.Average(p => p.Total), 2) : 0m,
            ImporteMaximo = hayDatos ? pedidos.Max(p => p.Total) : 0m,
            ImporteMinimo = hayDatos ? pedidos.Min(p => p.Total) : 0m,
            PedidosPagados = pedidos.Count(p => p.Pagado),
            PedidosPendientes = pedidos.Count(p => !p.Pagado)
        };
    }
}
