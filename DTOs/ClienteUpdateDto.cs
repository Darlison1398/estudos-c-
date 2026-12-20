namespace LojaVirtual.API.DTOs;

public class ClienteUpdateDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    //public List<EnderecoUpdateDto> Enderecos { get; set; } = new();
}