using Microsoft.AspNetCore.Mvc;
using LojaVirtual.API.Interfaces;
using LojaVirtual.API.DTOs;
namespace LojaVirtual.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriaController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriaController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodasCategorias()
    {
        var categorias = await _categoriaService.GetAllCategoriasAsync();
        return Ok(categorias);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterCategoriaPorId(int id)
    {
        var categoria = await _categoriaService.GetCategoriaByIdAsync(id);
        if (categoria == null) return NotFound();
        return Ok(categoria);
    }

    [HttpPost]
    public async Task<IActionResult> CriarCategoria(CategoriaCreateDto categoriaCreateDto)
    {
        var categoria = await _categoriaService.CreateCategoriaAsync(categoriaCreateDto);
        return StatusCode(201, categoria);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> AtualizarCategoria(int id, CategoriaUpdateDto categoriaUpdateDto)
    {
        var categoriaEditada = await _categoriaService.UpdateCategoriaAsync(id, categoriaUpdateDto);
        if (categoriaEditada == null) return NotFound();
        return Ok(categoriaEditada);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarCategoria(int id)
    {
        var categoriaDeletada = await _categoriaService.DeleteCategoriaAsync(id);
        if (!categoriaDeletada) return NotFound();
        return NoContent();
    }
    
}