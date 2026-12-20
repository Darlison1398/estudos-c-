using LojaVirtual.API.Models;
namespace LojaVirtual.API.Interfaces;

public interface IEnderecoRepository
{
    Task<List<Endereco>> GetAllEnderecosAsync();

    Task<Endereco?> GetEnderecoByIdAsync(int id);

    //Task<Endereco> CreateEnderecoAsync(Endereco endereco);

    Task UpdateEnderecoAsync(Endereco endereco);

    Task<bool> DeleteEnderecoAsync(int id);
}