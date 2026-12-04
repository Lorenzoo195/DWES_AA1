using AutoMapper;
using C3.Application.Interfaces;
using C3.Core.DTOs;
using C3.Core.Entities;
using C3.Core.Interfaces;

namespace C3.Application.Services;

public class PrendaService : IPrendaService
{
    private readonly IPrendaRepository _repository;
    private readonly IMapper _mapper;

    public PrendaService(IPrendaRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<Prenda>> GetAllAsync(PrendaFilters filter)
    {
        var prendas = await _repository.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(filter.Categoria))
        {
            prendas = prendas
                .Where(p => p.Categoria.Equals(filter.Categoria, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (filter.EsImpermeable.HasValue)
        {
            prendas = prendas
                .Where(p => p.EsImpermeable == filter.EsImpermeable.Value)
                .ToList();
        }

        if (filter.PrecioAscendente.HasValue)
        {
            prendas = filter.PrecioAscendente.Value
                ? prendas.OrderBy(p => p.Precio).ToList()
                : prendas.OrderByDescending(p => p.Precio).ToList();
        }

        return prendas;
    }

    public async Task<Prenda> GetByIdAsync(int id)
    {
        var prenda = await _repository.GetByIdAsync(id);
        if (prenda == null)
        {
            throw new KeyNotFoundException($"No se encontró la prenda con ID {id}.");
        }
        return prenda;
    }

    public async Task<Prenda> CreateAsync(CreatePrendaDto dto)
    {
        var nuevaPrenda = _mapper.Map<Prenda>(dto);
        await _repository.AddAsync(nuevaPrenda);
        return nuevaPrenda;
    }

    public async Task UpdateAsync(int id, CreatePrendaDto dto)
    {
        var prenda = await _repository.GetByIdAsync(id);
        if (prenda == null)
        {
            throw new KeyNotFoundException($"No se encontró la prenda con ID {id}.");
        }

        _mapper.Map(dto, prenda);
        await _repository.UpdateAsync(prenda);
    }

    public async Task DeleteAsync(int id)
    {
        var prenda = await _repository.GetByIdAsync(id);
        if (prenda == null)
        {
            throw new KeyNotFoundException($"No se encontró la prenda con ID {id}.");
        }

        await _repository.DeleteAsync(id);
    }

    public async Task<object> GetEstadisticasAsync()
    {
        var prendas = await _repository.GetAllAsync();
        bool hayDatos = prendas.Any();

        return new
        {
            TotalPrendas = prendas.Count,
            StockTotal = prendas.Sum(p => p.Stock),
            PrecioMedio = hayDatos ? Math.Round(prendas.Average(p => p.Precio), 2) : 0m,
            PrecioMaximo = hayDatos ? prendas.Max(p => p.Precio) : 0m,
            PrecioMinimo = hayDatos ? prendas.Min(p => p.Precio) : 0m,
            PorCategoria = prendas
                .GroupBy(p => p.Categoria)
                .Select(g => new
                {
                    Categoria = g.Key,
                    Cantidad = g.Count(),
                    StockCategoria = g.Sum(p => p.Stock)
                })
                .ToList()
        };
    }
}