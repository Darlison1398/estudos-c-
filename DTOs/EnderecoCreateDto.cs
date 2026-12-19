namespace LojaVirtual.API.DTOs;

public class EnderecoCreateDto
{
    public string Rua { get; set; } = string.Empty;
    public string? Numero { get; set; }
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
}