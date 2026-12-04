using C3.Application.Interfaces;
using C3.Core.DTOs;
using C3.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace C3.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EnvioController : ControllerBase
{
    private readonly IEnvioService _envioService;

    public EnvioController(IEnvioService envioService)
    {
        _envioService = envioService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Envio>>> GetAll([FromQuery] bool? entregado)
    {
        var envios = await _envioService.GetAllAsync(entregado);
        return Ok(envios);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Envio>> GetById([FromRoute] int id)
    {
        var envio = await _envioService.GetByIdAsync(id);
        return Ok(envio);
    }

    [HttpPost]
    public async Task<ActionResult<Envio>> Create([FromBody] CreateEnvioDto dto)
    {
        var nuevoEnvio = await _envioService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = nuevoEnvio.Id }, nuevoEnvio);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CreateEnvioDto dto)
    {
        await _envioService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await _envioService.DeleteAsync(id);
        return NoContent();
    }
}
