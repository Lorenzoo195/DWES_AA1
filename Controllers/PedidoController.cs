using Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Models;
using DTOs;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]
public class PedidoController : ControllerBase
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ILineaPedidoRepository _lineaRepository;
    private readonly IEnvioRepository _envioRepository;

    public PedidoController(
        IPedidoRepository pedidoRepository,
        ILineaPedidoRepository lineaRepository,
        IEnvioRepository envioRepository)
    {
        _pedidoRepository = pedidoRepository;
        _lineaRepository = lineaRepository;
        _envioRepository = envioRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Pedido>>> GetAll([FromQuery] PedidoFilters filter)
    {
        var pedidos = await _pedidoRepository.GetAllAsync();

        if (filter.Pagado.HasValue)
        {
            pedidos = pedidos.Where(p => p.Pagado == filter.Pagado.Value).ToList();
        }

        if (filter.MasRecientesPrimero.HasValue)
        {
            if (filter.MasRecientesPrimero.Value)
            {
                pedidos = pedidos.OrderByDescending(p => p.Fecha).ToList();
            }
            else
            {
                pedidos = pedidos.OrderBy(p => p.Fecha).ToList();
            }
        }

        return Ok(pedidos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Pedido>> GetById([FromRoute] int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            return NotFound();
        }
        return Ok(pedido);
    }

    [HttpPost]
    public async Task<ActionResult<Pedido>> Create([FromBody] CreatePedidoDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var nuevoPedido = new Pedido
        {
            Codigo = dto.Codigo,
            Total = dto.Total,
            Pagado = dto.Pagado,
            ClienteId = dto.ClienteId,
            Fecha = DateTime.Now
        };

        try
        {
            await _pedidoRepository.AddAsync(nuevoPedido);
            return CreatedAtAction(nameof(GetById), new { id = nuevoPedido.Id }, nuevoPedido);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest("El ID relacionado no existe.");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CreatePedidoDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            return NotFound();
        }

        pedido.Codigo = dto.Codigo;
        pedido.Total = dto.Total;
        pedido.Pagado = dto.Pagado;
        pedido.ClienteId = dto.ClienteId;

        try
        {
            await _pedidoRepository.UpdateAsync(pedido);
            return NoContent();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest("El ID relacionado no existe.");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            return NotFound();
        }

        try
        {
            await _pedidoRepository.DeleteAsync(id);
            return NoContent();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return Conflict("No se puede eliminar porque tiene registros asociados.");
        }
    }

    [HttpGet("{id}/lineaspedido")]
    public async Task<ActionResult<List<LineaPedido>>> GetLineasPedidoByPedido([FromRoute] int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            return NotFound();
        }

        var lineas = await _lineaRepository.GetByPedidoIdAsync(id);
        return Ok(lineas);
    }

    [HttpGet("{id}/envios")]
    public async Task<ActionResult<List<Envio>>> GetEnviosByPedido([FromRoute] int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            return NotFound();
        }

        var envios = await _envioRepository.GetByPedidoIdAsync(id);
        return Ok(envios);
    }
    [HttpGet("estadisticas")]
    public async Task<IActionResult> GetEstadisticas()
    {
        var pedidos = await _pedidoRepository.GetAllAsync();
        bool hayDatos = pedidos.Any();

        var estadisticas = new
        {
            TotalPedidos = pedidos.Count,
            FacturacionTotal = pedidos.Sum(p => p.Total),
            ImporteMedio = hayDatos ? Math.Round(pedidos.Average(p => p.Total), 2) : 0m,
            ImporteMaximo = hayDatos ? pedidos.Max(p => p.Total) : 0m,
            ImporteMinimo = hayDatos ? pedidos.Min(p => p.Total) : 0m,
            PedidosPagados = pedidos.Count(p => p.Pagado),
            PedidosPendientes = pedidos.Count(p => !p.Pagado)
        };

        return Ok(estadisticas);
    }
}
