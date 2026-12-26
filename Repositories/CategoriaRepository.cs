using LojaVirtual.API.Data;
using LojaVirtual.API.Interfaces;
using LojaVirtual.API.Models;
using Microsoft.EntityFrameworkCore;
namespace LojaVirtual.API.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly LojaVirtualContext _context;

    public CategoriaRepository (LojaVirtualContext context)
    {
        _context = context;
    }

    public async Task<List<Categoria>> GetAllCategoriasAsync()
    {
        return await _context.Categorias.ToListAsync();
    }

    public async Task<Categoria?> GetCategoriaByIdAsync(int id)
    {
        return await _context.Categorias.FirstOrDefaultAsync(c => c.IdCategoria == id);
    }

    public async Task<Categoria> CreateCategoriaAsync(Categoria categoria)
    {
        await _context.Categorias.AddAsync(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }

    public async Task UpdateCategoriaAsync(Categoria categoria)
    {
        _context.Categorias.Update(categoria);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteCategoriaAsync(int id)
    {
        var categoria = await _context.Categorias.FirstOrDefaultAsync(categoria => categoria.IdCategoria == id);
        if (categoria == null)
        {
            return false;
        }
        else
        {
            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}