using Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Models;
using DTOs;

namespace Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClienteController : ControllerBase
{
    private readonly IClienteRepository _repository;
    private readonly IPedidoRepository _pedidoRepository;

    public ClienteController(IClienteRepository repository, IPedidoRepository pedidoRepository)
    {
        _repository = repository;
        _pedidoRepository = pedidoRepository;

    }

    [HttpGet]
    public async Task<ActionResult<List<Cliente>>> GetAll([FromQuery] bool? esSocio)
    {
        var clientes = await _repository.GetAllAsync();
        if (esSocio.HasValue)
        {
            clientes = clientes.Where(c => c.EsSocioClub == esSocio.Value).ToList();
        }
        return Ok(clientes);
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<Cliente>> GetById([FromRoute] int id)
    {
        var cliente = await _repository.GetByIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }
        return Ok(cliente);
    }
    [HttpPost]
    public async Task<ActionResult<Cliente>> Create([FromBody] CreateClienteDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var nuevoCliente = new Cliente
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            EsSocioClub = dto.EsSocioClub
        };
        await _repository.AddAsync(nuevoCliente);
        return CreatedAtAction(nameof(GetById), new { id = nuevoCliente.Id }, nuevoCliente);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CreateClienteDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var acliente = await _repository.GetByIdAsync(id);
        if(acliente == null)
        {
            return NotFound();
        }
        acliente.Nombre = dto.Nombre;
        acliente.Email = dto.Email;
        acliente.EsSocioClub = dto.EsSocioClub;
        await _repository.UpdateAsync(acliente);
        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await _repository.GetByIdAsync(id);
        if (cliente == null)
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
    
    [HttpGet("{id}/pedidos")]
    public async Task<ActionResult<List<Pedido>>> GetPedidosByCliente([FromRoute] int id)    {
        var cliente = await _repository.GetByIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }
        var pedidos = await _pedidoRepository.GetByClienteIdAsync(id);
        return Ok(pedidos);
    } 
}