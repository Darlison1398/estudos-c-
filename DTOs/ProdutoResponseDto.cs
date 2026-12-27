//using LojaVirtual.API.Models;
namespace LojaVirtual.API.DTOs;

public class ProdutoResponseDto
{
    public int IdProduto {get; set;}
    public string Nome { get; set; } = null!;
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public int? Estoque { get; set; }
    public CategoriaResponseDto Categoria { get; set; }
}