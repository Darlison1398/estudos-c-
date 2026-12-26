using LojaVirtual.API.DTOs;
namespace LojaVirtual.API.Interfaces;

public interface ICategoriaService
{
    Task<List<CategoriaResponseDto>> GetAllCategoriasAsync();
    Task<CategoriaResponseDto?> GetCategoriaByIdAsync(int id);
    Task<CategoriaResponseDto> CreateCategoriaAsync(CategoriaCreateDto categoriaCreateDto);
    Task<CategoriaResponseDto?> UpdateCategoriaAsync(int id, CategoriaUpdateDto categoriaUpdateDto);
    Task<bool> DeleteCategoriaAsync(int id);
    
}