using LojaVirtual.API.Interfaces;
using LojaVirtual.API.DTOs;
using LojaVirtual.API.Models;
using Microsoft.EntityFrameworkCore;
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
                Enderecos = c.Enderecos.Select(e => new EnderecoResponseDto
                {
                    IdEndereco = e.IdEndereco,
                    IdCliente = e.IdCliente,
                    Rua = e.Rua,
                    Numero = e.Numero,
                    Cidade = e.Cidade,
                    Estado = e.Estado,
                    Cep = e.Cep
                }).ToList()
                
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
            DataCadastro = cliente.DataCadastro,
            Enderecos = cliente.Enderecos.Select(e => new EnderecoResponseDto
            {
                IdEndereco = e.IdEndereco,
                IdCliente = e.IdCliente,
                Rua = e.Rua,
                Numero = e.Numero,
                Cidade = e.Cidade,
                Estado = e.Estado,
                Cep = e.Cep
            }).ToList()
        };
    }
    
    public async Task<ClienteResponseDto> CreateClienteAsync(ClienteCreateDto clienteCreateDto)
    {
        var cliente = new Cliente
        {
            Nome = clienteCreateDto.Nome,
            Email = clienteCreateDto.Email,
            Telefone = clienteCreateDto.Telefone,
            Enderecos = clienteCreateDto.Enderecos.Select(e => new Endereco
            {
                Rua = e.Rua,
                Numero = e.Numero,
                Cidade = e.Cidade,
                Estado = e.Estado,
                Cep = e.Cep
            }).ToList()
        };

        var clienteResgistrado = await _clienteRepository.CreateClienteAsync(cliente);
        return new ClienteResponseDto
        {
            IdCliente = clienteResgistrado.IdCliente,
            Nome = clienteResgistrado.Nome,
            Email = clienteResgistrado.Email,
            Telefone = clienteResgistrado.Telefone,
            DataCadastro = clienteResgistrado.DataCadastro,
            Enderecos = clienteResgistrado.Enderecos.Select(e => new EnderecoResponseDto
            {
                IdEndereco = e.IdEndereco,
                Rua = e.Rua,
                Numero = e.Numero,
                Cidade = e.Cidade,
                Estado = e.Estado,
                Cep = e.Cep
            }).ToList()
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
        /*clienteExiste.Enderecos = clienteUpdateDto.Enderecos.Select(e => new Endereco
            {
                Rua = e.Rua,
                Numero = e.Numero,
                Cidade = e.Cidade,
                Estado = e.Estado,
                Cep = e.Cep
            }).ToList();*/
        
        await _clienteRepository.UpdateClienteAsync(clienteExiste);

        return new ClienteResponseDto
        {
            IdCliente = clienteExiste.IdCliente,
            Nome = clienteExiste.Nome,
            Email = clienteExiste.Email,
            Telefone = clienteExiste.Telefone,
            DataCadastro = clienteExiste.DataCadastro,
            Enderecos = clienteExiste.Enderecos.Select(e => new EnderecoResponseDto
            {
                IdEndereco = e.IdEndereco,
                IdCliente = e.IdCliente,
                Rua = e.Rua,
                Numero = e.Numero,
                Cidade = e.Cidade,
                Estado = e.Estado,
                Cep = e.Cep
            }).ToList()
        };
    }

    public async Task<bool> DeleteClienteAsync(int id)
    {
        return await _clienteRepository.DeleteClienteAsync(id);
    }
}