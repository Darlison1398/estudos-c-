namespace LojaVirtual.API.DTOs;

public class ClienteCreateDto
{
    public string Nome { get; set;} = string.Empty;
    public string Email { get; set;} = string.Empty;
    public string? Telefone { get; set; }
    public List<EnderecoCreateDto> Enderecos { get; set; } = new(); //o new() é uma forma abreviada de escrever "new List<EnderecoCreateDto>()" após o sinal de "="
}