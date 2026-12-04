using C3.Core.DTOs;
using C3.Core.Entities;

namespace C3.Application.Interfaces;

public interface IPrendaService
{
    Task<List<Prenda>> GetAllAsync(PrendaFilters filter);
    Task<Prenda> GetByIdAsync(int id);
    Task<Prenda> CreateAsync(CreatePrendaDto dto);
    Task UpdateAsync(int id, CreatePrendaDto dto);
    Task DeleteAsync(int id);
    Task<object> GetEstadisticasAsync();
}