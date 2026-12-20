using LojaVirtual.API.Data;
using LojaVirtual.API.Interfaces;
using LojaVirtual.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LojaVirtual.API.Repositories;

public class EnderecoRepository : IEnderecoRepository
{
    private readonly LojaVirtualContext _context;

    public EnderecoRepository(LojaVirtualContext context)
    {
        _context = context;
    }

    public async Task<List<Endereco>> GetAllEnderecosAsync()
    {
        return await _context.Enderecos.ToListAsync();
    }

    public async Task<Endereco?> GetEnderecoByIdAsync(int id)
    {
        return await _context.Enderecos.FindAsync(id);
    }

    /*public async Task<Endereco> CreateEnderecoAsync(Endereco endereco)
    {
        _context.Enderecos.Add(endereco);
        await _context.SaveChangesAsync();
        return endereco;
    }*/

    public async Task UpdateEnderecoAsync(Endereco endereco)
    {
        _context.Enderecos.Update(endereco);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteEnderecoAsync(int id)
    {
        var endereco = await _context.Enderecos.FindAsync(id);
        if (endereco == null) return false;

        _context.Enderecos.Remove(endereco);
        await _context.SaveChangesAsync();
        return true;
    }
}