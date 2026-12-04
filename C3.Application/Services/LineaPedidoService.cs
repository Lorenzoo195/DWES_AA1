using AutoMapper;
using C3.Application.Interfaces;
using C3.Core.DTOs;
using C3.Core.Entities;
using C3.Core.Interfaces;

namespace C3.Application.Services;

public class LineaPedidoService : ILineaPedidoService
{
    private readonly ILineaPedidoRepository _lineaRepository;
    private readonly IMapper _mapper;

    public LineaPedidoService(ILineaPedidoRepository lineaRepository, IMapper mapper)
    {
        _lineaRepository = lineaRepository;
        _mapper = mapper;
    }

    public async Task<LineaPedido> GetByIdAsync(int id)
    {
        var linea = await _lineaRepository.GetByIdAsync(id);
        if (linea == null)
        {
            throw new KeyNotFoundException($"No se encontró la línea de pedido con ID {id}.");
        }
        return linea;
    }

    public async Task<LineaPedido> CreateAsync(CreateLineaPedidoDto dto)
    {
        var nuevaLinea = _mapper.Map<LineaPedido>(dto);
        await _lineaRepository.AddAsync(nuevaLinea);
        return nuevaLinea;
    }

    public async Task DeleteAsync(int id)
    {
        var linea = await _lineaRepository.GetByIdAsync(id);
        if (linea == null)
        {
            throw new KeyNotFoundException($"No se encontró la línea de pedido con ID {id}.");
        }

        await _lineaRepository.DeleteAsync(id);
    }
}
