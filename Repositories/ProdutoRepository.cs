using LojaVirtual.API.Data;
using LojaVirtual.API.Interfaces;
using LojaVirtual.API.Models;
using Microsoft.EntityFrameworkCore;
public class ProdutoRepository : IProdutoRepository
{

    private readonly LojaVirtualContext _context;

    public ProdutoRepository(LojaVirtualContext context)
    {
        _context = context;
    }

    public async Task<List<Produto>> GetAllProdutosAsync()
    {
        return await _context.Produtos
        .Include(p=> p.IdCategoriaNavigation)
        .ToListAsync();
    }

    public async Task<Produto?> GetProdutoByIdAsync(int id)
    {
        return await _context.Produtos
        .Include(p=> p.IdCategoriaNavigation)
        .FirstOrDefaultAsync(p => p.IdProduto == id);
    }

    public async Task<Produto> CreateProdutoAsync(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task UpdateProdutoAsync(Produto produto)
    {
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteProdutoAsync(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return false;

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
        return true;
    }
    
}