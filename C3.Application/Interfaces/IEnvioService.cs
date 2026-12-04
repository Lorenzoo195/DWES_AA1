using C3.Core.DTOs;
using C3.Core.Entities;

namespace C3.Application.Interfaces;

public interface IEnvioService
{
    Task<List<Envio>> GetAllAsync(bool? entregado);
    Task<Envio> GetByIdAsync(int id);
    Task<Envio> CreateAsync(CreateEnvioDto dto);
    Task UpdateAsync(int id, CreateEnvioDto dto);
    Task DeleteAsync(int id);
}
