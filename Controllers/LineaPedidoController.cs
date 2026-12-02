using Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Models;
using DTOs;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]
public class LineaPedidoController : ControllerBase
{
    private readonly ILineaPedidoRepository _lineaRepository;

    public LineaPedidoController(ILineaPedidoRepository lineaRepository)
    {
        _lineaRepository = lineaRepository;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LineaPedido>> GetById([FromRoute] int id)
    {
        var linea = await _lineaRepository.GetByIdAsync(id);
        if (linea == null)
        {
            return NotFound();
        }
        return Ok(linea);
    }

    [HttpPost]
    public async Task<ActionResult<LineaPedido>> Create([FromBody] CreateLineaPedidoDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var nuevaLinea = new LineaPedido
        {
            Cantidad = dto.Cantidad,
            PrecioUnitario = dto.PrecioUnitario,
            PedidoId = dto.PedidoId,
            PrendaId = dto.PrendaId
        };

        try
        {
            await _lineaRepository.AddAsync(nuevaLinea);
            return CreatedAtAction(nameof(GetById), new { id = nuevaLinea.Id }, nuevaLinea);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest("El ID relacionado no existe.");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var linea = await _lineaRepository.GetByIdAsync(id);
        if (linea == null)
        {
            return NotFound();
        }

        await _lineaRepository.DeleteAsync(id);
        return NoContent();
    }
}
