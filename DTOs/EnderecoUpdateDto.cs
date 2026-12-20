namespace LojaVirtual.API.DTOs;

public class EnderecoUpdateDto
{
    //public int? IdEndereco { get; set; }
    public string Rua { get; set; } = string.Empty;
    public string? Numero { get; set; }
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
}