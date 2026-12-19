using LojaVirtual.API.Interfaces;
using LojaVirtual.API.DTOs;
using LojaVirtual.API.Models;

namespace LojaVirtual.API.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<List<ClienteResponseDto>> GetAllClientesAsync()
    {
        var clientes = await _clienteRepository.GetAllClientesAsync();
        return clientes.Select(c => new ClienteResponseDto
        {
                IdCliente = c.IdCliente,
                Nome = c.Nome,
                Email = c.Email,
                Telefone = c.Telefone,
                DataCadastro = c.DataCadastro,
        }).ToList();
    }

    public async Task<ClienteResponseDto?> GetClienteByIdAsync(int id)
    {
        var cliente = await _clienteRepository.GetClienteByIdAsync(id);

        if (cliente == null)
        {
            return null;
        }

        return new ClienteResponseDto
        {
            IdCliente = cliente.IdCliente,
            Nome = cliente.Nome,
            Email = cliente.Email,
            Telefone = cliente.Telefone,
            DataCadastro = cliente.DataCadastro
        };
    }
    
    public async Task<ClienteResponseDto> CreateClienteAsync(ClienteCreateDto clienteCreateDto)
    {
        var cliente = new Cliente
        {
            Nome = clienteCreateDto.Nome,
            Email = clienteCreateDto.Email,
            Telefone = clienteCreateDto.Telefone
        };

        var clienteResgistrado = await _clienteRepository.CreateClienteAsync(cliente);
        return new ClienteResponseDto
        {
            IdCliente = clienteResgistrado.IdCliente,
            Nome = clienteResgistrado.Nome,
            Email = clienteResgistrado.Email,
            Telefone = clienteResgistrado.Telefone,
            DataCadastro = clienteResgistrado.DataCadastro
        };
    }

    public async Task<ClienteResponseDto?> UpdateClienteAsync(int id, ClienteUpdateDto clienteUpdateDto)
    {
        var clienteExiste = await _clienteRepository.GetClienteByIdAsync(id);

        if (clienteExiste == null)
        {
            return null;
        }

        clienteExiste.Nome = clienteUpdateDto.Nome;
        clienteExiste.Email = clienteUpdateDto.Email;
        clienteExiste.Telefone = clienteUpdateDto.Telefone;
        
        await _clienteRepository.UpdateClienteAsync(clienteExiste);

        return new ClienteResponseDto
        {
            IdCliente = clienteExiste.IdCliente,
            Nome = clienteExiste.Nome,
            Email = clienteExiste.Email,
            Telefone = clienteExiste.Telefone,
            DataCadastro = clienteExiste.DataCadastro
        };
    }

    public async Task<bool> DeleteClienteAsync(int id)
    {
        return await _clienteRepository.DeleteClienteAsync(id);
    }
}