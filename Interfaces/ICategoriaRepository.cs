using LojaVirtual.API.Models;
namespace LojaVirtual.API.Interfaces;

public interface ICategoriaRepository
{
    Task<List<Categoria>> GetAllCategoriasAsync();
    Task<Categoria?> GetCategoriaByIdAsync(int id);
    Task<Categoria> CreateCategoriaAsync(Categoria categoria);
    Task UpdateCategoriaAsync(Categoria categoria);
    Task <bool> DeleteCategoriaAsync(int id);
}