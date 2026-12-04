using AutoMapper;
using C3.Application.Interfaces;
using C3.Core.DTOs;
using C3.Core.Entities;
using C3.Core.Interfaces;

namespace C3.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;

    public ClienteService(
        IClienteRepository clienteRepository,
        IPedidoRepository pedidoRepository,
        IMapper mapper)
    {
        _clienteRepository = clienteRepository;
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
    }

    public async Task<List<Cliente>> GetAllAsync(bool? esSocio)
    {
        var clientes = await _clienteRepository.GetAllAsync();

        if (esSocio.HasValue)
        {
            clientes = clientes.Where(c => c.EsSocioClub == esSocio.Value).ToList();
        }

        return clientes;
    }

    public async Task<Cliente> GetByIdAsync(int id)
    {
        var cliente = await _clienteRepository.GetByIdAsync(id);
        if (cliente == null)
        {
            throw new KeyNotFoundException($"No se encontró el cliente con ID {id}.");
        }
        return cliente;
    }

    public async Task<Cliente> CreateAsync(CreateClienteDto dto)
    {
        var nuevoCliente = _mapper.Map<Cliente>(dto);
        await _clienteRepository.AddAsync(nuevoCliente);
        return nuevoCliente;
    }

    public async Task UpdateAsync(int id, CreateClienteDto dto)
    {
        var cliente = await _clienteRepository.GetByIdAsync(id);
        if (cliente == null)
        {
            throw new KeyNotFoundException($"No se encontró el cliente con ID {id}.");
        }

        _mapper.Map(dto, cliente);
        await _clienteRepository.UpdateAsync(cliente);
    }

    public async Task DeleteAsync(int id)
    {
        var cliente = await _clienteRepository.GetByIdAsync(id);
        if (cliente == null)
        {
            throw new KeyNotFoundException($"No se encontró el cliente con ID {id}.");
        }

        await _clienteRepository.DeleteAsync(id);
    }

    public async Task<List<Pedido>> GetPedidosByClienteAsync(int id)
    {
        var cliente = await _clienteRepository.GetByIdAsync(id);
        if (cliente == null)
        {
            throw new KeyNotFoundException($"No se encontró el cliente con ID {id}.");
        }

        return await _pedidoRepository.GetByClienteIdAsync(id);
    }
}
