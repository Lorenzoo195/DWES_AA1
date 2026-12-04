using C3.Application.Interfaces;
using C3.Core.DTOs;
using C3.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace C3.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PrendaController : ControllerBase
{
    private readonly IPrendaService _prendaService;

    public PrendaController(IPrendaService prendaService)
    {
        _prendaService = prendaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Prenda>>> GetAll([FromQuery] PrendaFilters filter)
    {
        var prendas = await _prendaService.GetAllAsync(filter);
        return Ok(prendas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Prenda>> GetById([FromRoute] int id)
    {
        var prenda = await _prendaService.GetByIdAsync(id);
        return Ok(prenda);
    }

    [HttpPost]
    public async Task<ActionResult<Prenda>> Create([FromBody] CreatePrendaDto dto)
    {
        var nuevaPrenda = await _prendaService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = nuevaPrenda.Id }, nuevaPrenda);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CreatePrendaDto dto)
    {
        await _prendaService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await _prendaService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("estadisticas")]
    public async Task<IActionResult> GetEstadisticas()
    {
        var estadisticas = await _prendaService.GetEstadisticasAsync();
        return Ok(estadisticas);
    }
}
