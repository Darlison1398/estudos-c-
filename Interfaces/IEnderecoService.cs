using LojaVirtual.API.DTOs;
namespace LojaVirtual.API.Interfaces;
public interface IEnderecoService
{
    Task<List<EnderecoResponseDto>> GetAllEnderecosAsync();
    Task<EnderecoResponseDto?> GetEnderecoByIdAsync(int id);
    //Task<EnderecoResponseDto> CreateEnderecoAsync(EnderecoCreateDto enderecoCreateDto);
    Task <EnderecoResponseDto?> UpdateEnderecoAsync(int id, EnderecoUpdateDto enderecoUpdateDto);
    Task<bool> DeleteEnderecoAsync(int id);
}