using Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Models;
using DTOs;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]
public class PrendaController : ControllerBase
{
    private readonly IPrendaRepository _repository;
    public PrendaController(IPrendaRepository repository)
    {
        _repository = repository;
    }
    [HttpGet]
    public async Task<ActionResult<List<Prenda>>> GetAll(
        [FromQuery] PrendaFilters filter)
    {
        var prendas = await _repository.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(filter.Categoria))
        {
            prendas = prendas.Where(p => p.Categoria.Equals(filter.Categoria, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        if (filter.EsImpermeable.HasValue)
        {
            prendas = prendas.Where(p => p.EsImpermeable == filter.EsImpermeable.Value).ToList();
        }
        if (filter.PrecioAscendente.HasValue)
        {
            if (filter.PrecioAscendente.Value)
            {
                prendas = prendas.OrderBy(p => p.Precio).ToList();
            }
            else
            {
                prendas = prendas.OrderByDescending(p => p.Precio).ToList();
            }
        }
        return Ok(prendas);
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<Prenda>> GetById([FromRoute] int id)
    {
        var prenda = await _repository.GetByIdAsync(id);
        if (prenda == null)
        {
            return NotFound();
        }
        return Ok(prenda);
    }
    [HttpPost]
    public async Task<ActionResult<Prenda>> Create([FromBody] CreatePrendaDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var nuevaPrenda = new Prenda
        {
            Nombre = dto.Nombre,
            Categoria = dto.Categoria,
            Precio = dto.Precio,
            Stock = dto.Stock,
            EsImpermeable = dto.EsImpermeable
        };

        await _repository.AddAsync(nuevaPrenda);
        return CreatedAtAction(nameof(GetById), new { id = nuevaPrenda.Id }, nuevaPrenda);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CreatePrendaDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var aprenda = await _repository.GetByIdAsync(id);
        if (aprenda == null)
        {
            return NotFound();
        }

        aprenda.Nombre = dto.Nombre;
        aprenda.Categoria = dto.Categoria;
        aprenda.Precio = dto.Precio;
        aprenda.Stock = dto.Stock;
        aprenda.EsImpermeable = dto.EsImpermeable;

        await _repository.UpdateAsync(aprenda);
        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var prenda = await _repository.GetByIdAsync(id);
        if (prenda == null)
        {
            return NotFound();
        }
        try
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return Conflict("No se puede eliminar porque tiene registros asociados.");
        }
    }
    [HttpGet("estadisticas")]
    public async Task<IActionResult> GetEstadisticas()
    {
        var prendas = await _repository.GetAllAsync();
        bool hayDatos = prendas.Any();

        var estadisticas = new
        {
            TotalPrendas = prendas.Count,
            StockTotal = prendas.Sum(p => p.Stock),
            PrecioMedio = hayDatos ? Math.Round(prendas.Average(p => p.Precio), 2) : 0m,
            PrecioMaximo = hayDatos ? prendas.Max(p => p.Precio) : 0m,
            PrecioMinimo = hayDatos ? prendas.Min(p => p.Precio) : 0m,
            PorCategoria = prendas
                .GroupBy(p => p.Categoria)
                .Select(g => new
                {
                    Categoria = g.Key,
                    Cantidad = g.Count(),
                    StockCategoria = g.Sum(p => p.Stock)
                })
                .ToList()
        };

        return Ok(estadisticas);
    }
}