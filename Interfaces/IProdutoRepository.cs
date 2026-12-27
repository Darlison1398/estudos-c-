using LojaVirtual.API.Models;
namespace LojaVirtual.API.Interfaces
{
    public interface IProdutoRepository
    {
        Task<List<Produto>> GetAllProdutosAsync();
        Task<Produto?> GetProdutoByIdAsync(int id);
        Task<Produto> CreateProdutoAsync(Produto produto);
        Task UpdateProdutoAsync(Produto produto);
        Task<bool> DeleteProdutoAsync(int id);
    }
}