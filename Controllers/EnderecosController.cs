using Microsoft.AspNetCore.Mvc;
using LojaVirtual.API.Interfaces;
using LojaVirtual.API.DTOs;
namespace LojaVirtual.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnderecosController : ControllerBase
{
    private readonly IEnderecoService _enderecoService;

    public EnderecosController(IEnderecoService enderecoService)
    {
        _enderecoService = enderecoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEnderecos()
    {
        var enderecos = await _enderecoService.GetAllEnderecosAsync();
        return Ok(enderecos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEnderecoById(int id)
    {
        var endereco = await _enderecoService.GetEnderecoByIdAsync(id);
        if (endereco == null) return NotFound();
        return Ok(endereco);
        
    }

    /*[HttpPost]
    public async Task<IActionResult> CriarEndereco(EnderecoCreateDto enderecoCreateDto)
    {
        var endereco = await _enderecoService.CreateEnderecoAsync(enderecoCreateDto);
        return StatusCode(201, endereco);
    }*/

    [HttpPut("{id}")]
    public async Task<IActionResult> AtualizarEndereco(int id, EnderecoUpdateDto enderecoUpdateDto)
    {
        var enderecoEditado = await _enderecoService.UpdateEnderecoAsync(id, enderecoUpdateDto);
        if (enderecoEditado == null) return NotFound();
        return Ok(enderecoEditado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarEndereco(int id)
    {
        var enderecoDeletado = await _enderecoService.DeleteEnderecoAsync(id);
        if (!enderecoDeletado) return NotFound();
        return NoContent();
    }
}