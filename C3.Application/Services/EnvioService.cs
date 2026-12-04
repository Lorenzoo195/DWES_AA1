using AutoMapper;
using C3.Application.Interfaces;
using C3.Core.DTOs;
using C3.Core.Entities;
using C3.Core.Interfaces;

namespace C3.Application.Services;

public class EnvioService : IEnvioService
{
    private readonly IEnvioRepository _envioRepository;
    private readonly IMapper _mapper;

    public EnvioService(IEnvioRepository envioRepository, IMapper mapper)
    {
        _envioRepository = envioRepository;
        _mapper = mapper;
    }

    public async Task<List<Envio>> GetAllAsync(bool? entregado)
    {
        var envios = await _envioRepository.GetAllAsync();

        if (entregado.HasValue)
        {
            envios = envios.Where(e => e.Entregado == entregado.Value).ToList();
        }

        return envios;
    }

    public async Task<Envio> GetByIdAsync(int id)
    {
        var envio = await _envioRepository.GetByIdAsync(id);
        if (envio == null)
        {
            throw new KeyNotFoundException($"No se encontró el envío con ID {id}.");
        }
        return envio;
    }

    public async Task<Envio> CreateAsync(CreateEnvioDto dto)
    {
        var nuevoEnvio = _mapper.Map<Envio>(dto);
        await _envioRepository.AddAsync(nuevoEnvio);
        return nuevoEnvio;
    }

    public async Task UpdateAsync(int id, CreateEnvioDto dto)
    {
        var envio = await _envioRepository.GetByIdAsync(id);
        if (envio == null)
        {
            throw new KeyNotFoundException($"No se encontró el envío con ID {id}.");
        }

        _mapper.Map(dto, envio);
        await _envioRepository.UpdateAsync(envio);
    }

    public async Task DeleteAsync(int id)
    {
        var envio = await _envioRepository.GetByIdAsync(id);
        if (envio == null)
        {
            throw new KeyNotFoundException($"No se encontró el envío con ID {id}.");
        }

        await _envioRepository.DeleteAsync(id);
    }
}
