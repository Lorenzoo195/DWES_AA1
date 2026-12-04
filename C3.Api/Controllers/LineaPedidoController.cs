using C3.Application.Interfaces;
using C3.Core.DTOs;
using C3.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace C3.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LineaPedidoController : ControllerBase
{
    private readonly ILineaPedidoService _lineaPedidoService;

    public LineaPedidoController(ILineaPedidoService lineaPedidoService)
    {
        _lineaPedidoService = lineaPedidoService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LineaPedido>> GetById([FromRoute] int id)
    {
        var linea = await _lineaPedidoService.GetByIdAsync(id);
        return Ok(linea);
    }

    [HttpPost]
    public async Task<ActionResult<LineaPedido>> Create([FromBody] CreateLineaPedidoDto dto)
    {
        var nuevaLinea = await _lineaPedidoService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = nuevaLinea.Id }, nuevaLinea);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await _lineaPedidoService.DeleteAsync(id);
        return NoContent();
    }
}
