namespace LojaVirtual.API.DTOs;

public class CategoriaResponseDto
{
    public int IdCategoria { get; set; }
    public string Nome { get; set;} = string.Empty;
    public string Descricao { get; set;} = null;
}