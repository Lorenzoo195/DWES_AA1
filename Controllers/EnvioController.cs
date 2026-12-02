using Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Models;
using DTOs;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]

public class EnvioController : ControllerBase
{
    private readonly IEnvioRepository _envioRepository;

    public EnvioController(IEnvioRepository envioRepository, IPedidoRepository pedidoRepository)
    {
        _envioRepository = envioRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Envio>>> GetAll ([FromQuery] bool? entregado)
    {
        var envios = await _envioRepository.GetAllAsync();
        if (entregado.HasValue)
        {
           envios = envios.Where( e => e.Entregado == entregado.Value).ToList();
        }
        return Ok(envios);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Envio>> GetById([FromRoute] int id)
    {
        var envio = await _envioRepository.GetByIdAsync(id);
        if(envio == null)
        {
            return NotFound();
        }
        return Ok(envio);
    }

    [HttpPost]
    public async Task<ActionResult<Envio>> Create([FromBody] CreateEnvioDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var nuevoEnvio = new Envio
        {
            Empresa = dto.Empresa,
            Coste = dto.Coste,
            Entregado = dto.Entregado,
            PedidoId = dto.PedidoId
        };
        try
        {
            await _envioRepository.AddAsync(nuevoEnvio);
            return CreatedAtAction(nameof(GetById), new {id = nuevoEnvio.Id}, nuevoEnvio);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest("El ID relacionado no existe.");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CreateEnvioDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var envio = await _envioRepository.GetByIdAsync(id);
        if(envio == null)
        {
            return NotFound();
        }
        envio.Empresa = dto.Empresa;
        envio.Coste = dto.Coste;
        envio.Entregado = dto.Entregado;
        envio.PedidoId = dto.PedidoId;
        try
        {
            await _envioRepository.UpdateAsync(envio);
            return NoContent();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest("El ID relacionado no existe.");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var envio = await _envioRepository.GetByIdAsync(id);
        if(envio == null)
        {
            return NotFound();
        }
        await _envioRepository.DeleteAsync(id);
        return NoContent();
    }
}