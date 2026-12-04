using C3.Core.DTOs;
using C3.Core.Entities;

namespace C3.Application.Interfaces;

public interface IClienteService
{
    Task<List<Cliente>> GetAllAsync(bool? esSocio);
    Task<Cliente> GetByIdAsync(int id);
    Task<Cliente> CreateAsync(CreateClienteDto dto);
    Task UpdateAsync(int id, CreateClienteDto dto);
    Task DeleteAsync(int id);
    Task<List<Pedido>> GetPedidosByClienteAsync(int id);
}
