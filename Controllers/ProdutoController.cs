using Microsoft.AspNetCore.Mvc;
using LojaVirtual.API.Interfaces;
using LojaVirtual.API.DTOs;
namespace LojaVirtual.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutoController : ControllerBase
{
    private readonly IProdutoService _produtoService;

    public ProdutoController(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllProdutosAsync()
    {
        var produtos = await _produtoService.GetAllProdutosAsync();
        return Ok(produtos);
        
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProdutoByIdAsync(int id)
    {
        var produto = await _produtoService.GetProdutoByIdAsync(id);
        if (produto == null) return NotFound();
        return Ok(produto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProdutoAsync(ProdutoCreateDto produtoDto)
    {
        var produtoCriado = await _produtoService.CreateProdutoAsync(produtoDto);
        return StatusCode(201, produtoCriado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProdutoAsync(int id, ProdutoUpdateDto produtoUpdateDto)
    {
        var produtoEditado = await _produtoService.UpdateProdutoAsync(id, produtoUpdateDto);
        if (produtoEditado == null) return null;
        return Ok(produtoEditado);
        
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProdutoAsync(int id)
    {
        var produtoApagado = await _produtoService.DeleteProdutoAsync(id);
        if (produtoApagado == null) return NotFound();
        return NoContent();
    }

}