using C3.Application.Interfaces;
using C3.Core.DTOs;
using C3.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace C3.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClienteController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClienteController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Cliente>>> GetAll([FromQuery] bool? esSocio)
    {
        var clientes = await _clienteService.GetAllAsync(esSocio);
        return Ok(clientes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Cliente>> GetById([FromRoute] int id)
    {
        var cliente = await _clienteService.GetByIdAsync(id);
        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<Cliente>> Create([FromBody] CreateClienteDto dto)
    {
        var nuevoCliente = await _clienteService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = nuevoCliente.Id }, nuevoCliente);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CreateClienteDto dto)
    {
        await _clienteService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await _clienteService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/pedidos")]
    public async Task<ActionResult<List<Pedido>>> GetPedidosByCliente([FromRoute] int id)
    {
        var pedidos = await _clienteService.GetPedidosByClienteAsync(id);
        return Ok(pedidos);
    }
}
