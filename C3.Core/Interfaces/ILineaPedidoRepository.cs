using C3.Core.Entities;

namespace C3.Core.Interfaces;

public interface ILineaPedidoRepository
{
    Task<List<LineaPedido>> GetByPedidoIdAsync(int pedidoId);
    Task<LineaPedido?> GetByIdAsync(int id);
    Task AddAsync(LineaPedido linea);
    Task DeleteAsync(int id);
}
