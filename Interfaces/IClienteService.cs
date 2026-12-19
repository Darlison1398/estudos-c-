using LojaVirtual.API.DTOs;
namespace LojaVirtual.API.Interfaces;
public interface IClienteService
{
    Task<List<ClienteResponseDto>> GetAllClientesAsync();
    Task<ClienteResponseDto?> GetClienteByIdAsync(int id);
    Task<ClienteResponseDto> CreateClienteAsync(ClienteCreateDto clienteCreateDto);
    Task <ClienteResponseDto?> UpdateClienteAsync(int id, ClienteUpdateDto clienteUpdateDto);
    Task<bool> DeleteClienteAsync(int id);
}