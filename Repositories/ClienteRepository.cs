using LojaVirtual.API.Data;
using LojaVirtual.API.Interfaces;
using LojaVirtual.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LojaVirtual.API.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly LojaVirtualContext _context;

        public ClienteRepository(LojaVirtualContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> GetAllClientesAsync()
        {
            return await _context.Clientes
                        .Include(c => c.Enderecos)
                        .ToListAsync();
        }

        public async Task<Cliente?> GetClienteByIdAsync(int id)
        {
            return await _context.Clientes
                        .Include(c => c.Enderecos)
                        .FirstOrDefaultAsync(c => c.IdCliente == id);
        }

        public async Task<Cliente> CreateClienteAsync(Cliente cliente)
        {
            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task UpdateClienteAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteClienteAsync(int id)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.IdCliente == id);
            if (cliente == null)
            {
                return false;
            } 
            else
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
                return true;
            }
        }


    }
}