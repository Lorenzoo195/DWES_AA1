using C3.Application.Interfaces;
using C3.Core.DTOs;
using C3.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace C3.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PedidoController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidoController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Pedido>>> GetAll([FromQuery] PedidoFilters filter)
    {
        var pedidos = await _pedidoService.GetAllAsync(filter);
        return Ok(pedidos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Pedido>> GetById([FromRoute] int id)
    {
        var pedido = await _pedidoService.GetByIdAsync(id);
        return Ok(pedido);
    }

    [HttpPost]
    public async Task<ActionResult<Pedido>> Create([FromBody] CreatePedidoDto dto)
    {
        var nuevoPedido = await _pedidoService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = nuevoPedido.Id }, nuevoPedido);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CreatePedidoDto dto)
    {
        await _pedidoService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await _pedidoService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/lineaspedido")]
    public async Task<ActionResult<List<LineaPedido>>> GetLineasPedidoByPedido([FromRoute] int id)
    {
        var lineas = await _pedidoService.GetLineasByPedidoAsync(id);
        return Ok(lineas);
    }

    [HttpGet("{id}/envios")]
    public async Task<ActionResult<List<Envio>>> GetEnviosByPedido([FromRoute] int id)
    {
        var envios = await _pedidoService.GetEnviosByPedidoAsync(id);
        return Ok(envios);
    }

    [HttpGet("estadisticas")]
    public async Task<IActionResult> GetEstadisticas()
    {
        var estadisticas = await _pedidoService.GetEstadisticasAsync();
        return Ok(estadisticas);
    }
}
