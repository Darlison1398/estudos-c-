namespace LojaVirtual.API.DTOs;

public class ProdutoCreateDto
{
    public string Nome { get; set; } = null!;
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public int? Estoque { get; set; }
    public int IdCategoria { get; set; }
}