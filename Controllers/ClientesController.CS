using Microsoft.AspNetCore.Mvc;
using LojaVirtual.API.Interfaces;
using LojaVirtual.API.DTOs;
namespace LojaVirtual.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllClientes()
    {
        var clientes = await _clienteService.GetAllClientesAsync();
        return Ok(clientes);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetClienteById(int id)
    {
        var cliente = await _clienteService.GetClienteByIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }
        return Ok(cliente);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCliente(ClienteCreateDto clienteCreateDto)
    {
        var cliente = await _clienteService.CreateClienteAsync(clienteCreateDto);
        return StatusCode(201, cliente);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCliente(int id, ClienteUpdateDto clienteUpdateDto)
    {
        var clienteEditado = await _clienteService.UpdateClienteAsync(id, clienteUpdateDto);
        if (clienteEditado == null)
        {
            return NotFound();
        }
        return Ok(clienteEditado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCliente(int id)
    {
        var clienteDeletado = await _clienteService.DeleteClienteAsync(id);
        if (!clienteDeletado)
        {
            return NotFound();
        }
        return NoContent();

    }
}