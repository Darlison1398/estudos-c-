namespace LojaVirtual.API.DTOs;

public class EnderecoResponseDto
{
    public int IdEndereco {get; set;}
    public int IdCliente { get; set;}
    public string Rua { get; set;} = null!;
    public string? Numero { get; set;}
    public string Cidade { get; set;} = null!;
    public string? Estado { get; set; }
    public string? Cep { get; set; }
}