using C3.Core.DTOs;
using C3.Core.Entities;

namespace C3.Application.Interfaces;

public interface IPedidoService
{
    Task<List<Pedido>> GetAllAsync(PedidoFilters filter);
    Task<Pedido> GetByIdAsync(int id);
    Task<Pedido> CreateAsync(CreatePedidoDto dto);
    Task UpdateAsync(int id, CreatePedidoDto dto);
    Task DeleteAsync(int id);
    Task<List<LineaPedido>> GetLineasByPedidoAsync(int id);
    Task<List<Envio>> GetEnviosByPedidoAsync(int id);
    Task<object> GetEstadisticasAsync();
}
