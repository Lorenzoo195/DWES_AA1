using C3.Core.DTOs;
using C3.Core.Entities;

namespace C3.Application.Interfaces;

public interface ILineaPedidoService
{
    Task<LineaPedido> GetByIdAsync(int id);
    Task<LineaPedido> CreateAsync(CreateLineaPedidoDto dto);
    Task DeleteAsync(int id);
}
