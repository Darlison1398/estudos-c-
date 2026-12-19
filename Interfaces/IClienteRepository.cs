using LojaVirtual.API.Models;
namespace LojaVirtual.API.Interfaces;

public interface IClienteRepository
{
    Task<List<Cliente>> GetAllClientesAsync();

    Task<Cliente?> GetClienteByIdAsync(int id);

    Task<Cliente> CreateClienteAsync(Cliente cliente);

    Task UpdateClienteAsync(Cliente cliente);

    Task<bool> DeleteClienteAsync(int id);
}