using LojaVirtual.API.DTOs;
namespace LojaVirtual.API.Interfaces;

public interface IProdutoService
{
    Task<List<ProdutoResponseDto>> GetAllProdutosAsync();
    Task<ProdutoResponseDto?> GetProdutoByIdAsync(int id);
    Task<ProdutoResponseDto> CreateProdutoAsync(ProdutoCreateDto produtoDto);
    Task<ProdutoResponseDto?> UpdateProdutoAsync(int id, ProdutoUpdateDto produtoUpdateDto);
    Task<bool> DeleteProdutoAsync(int id);
}