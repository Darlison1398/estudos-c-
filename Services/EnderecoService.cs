using LojaVirtual.API.Interfaces;
using LojaVirtual.API.DTOs;
using LojaVirtual.API.Models;
//using Microsoft.EntityFrameworkCore;
namespace LojaVirtual.API.Services;

public class EnderecoService : IEnderecoService
{
    private readonly IEnderecoRepository _enderecoRepository;

    public EnderecoService(IEnderecoRepository enderecoRepository)
    {
        _enderecoRepository = enderecoRepository;
    }

    public async Task<List<EnderecoResponseDto>> GetAllEnderecosAsync()
    {
        var enderecos = await _enderecoRepository.GetAllEnderecosAsync();
        return enderecos.Select(e => new EnderecoResponseDto
        {
            IdEndereco = e.IdEndereco,
            IdCliente = e.IdCliente,
            Rua = e.Rua,
            Numero = e.Numero,
            Cidade = e.Cidade,
            Estado = e.Estado,
            Cep = e.Cep
        }).ToList();
    }

    public async Task<EnderecoResponseDto?> GetEnderecoByIdAsync(int id)
    {
        var endereco = await _enderecoRepository.GetEnderecoByIdAsync(id);
        if (endereco == null) return null;

        return new EnderecoResponseDto
        {
            IdEndereco = endereco.IdEndereco,
            IdCliente = endereco.IdCliente,
            Rua = endereco.Rua,
            Numero = endereco.Numero,
            Cidade = endereco.Cidade,
            Estado = endereco.Estado,
            Cep = endereco.Cep
        };
    }

    /*public async Task<EnderecoResponseDto> CreateEnderecoAsync(EnderecoCreateDto enderecoDto)
    {
        var endereco = new Endereco
        {
            Rua = enderecoDto.Rua,
            Numero = enderecoDto.Numero,
            Cidade = enderecoDto.Cidade,
            Estado = enderecoDto.Estado,
            Cep = enderecoDto.Cep
        };
        var createdEndereco = await _enderecoRepository.CreateEnderecoAsync(endereco);
        return new EnderecoResponseDto
        {
            IdEndereco = createdEndereco.IdEndereco,
            Rua = createdEndereco.Rua,
            Numero = createdEndereco.Numero,
            Cidade = createdEndereco.Cidade,
            Estado = createdEndereco.Estado,
            Cep = createdEndereco.Cep
        };
    }*/

    public async Task<EnderecoResponseDto?> UpdateEnderecoAsync(int id, EnderecoUpdateDto enderecoUpdateDto)
    { 
        var endereco = await _enderecoRepository.GetEnderecoByIdAsync(id);
        if (endereco == null) return null;

        endereco.Rua = enderecoUpdateDto.Rua;
        endereco.Numero = enderecoUpdateDto.Numero;
        endereco.Cidade = enderecoUpdateDto.Cidade;
        endereco.Estado = enderecoUpdateDto.Estado;
        endereco.Cep = enderecoUpdateDto.Cep;

        await _enderecoRepository.UpdateEnderecoAsync(endereco);

        return new EnderecoResponseDto
        {
            IdEndereco = endereco.IdEndereco,
            IdCliente = endereco.IdCliente,
            Rua = endereco.Rua,
            Numero = endereco.Numero,
            Cidade = endereco.Cidade,
            Estado = endereco.Estado,
            Cep = endereco.Cep
        };
    }

    public async Task<bool> DeleteEnderecoAsync(int id)
    {
        return await _enderecoRepository.DeleteEnderecoAsync(id);
    }

}