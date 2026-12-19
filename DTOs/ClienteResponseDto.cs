namespace LojaVirtual.API.DTOs;

public class ClienteResponseDto
{
    public int IdCliente { get; set; }
    public string Nome { get; set;} = string.Empty;
    public string Email { get; set;} = string.Empty;
    public string? Telefone { get; set; }
    public DateTime? DataCadastro { get; set; }
    public List<EnderecoResponseDto> Enderecos { get; set; } = new();
}