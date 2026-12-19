using System;
using System.Collections.Generic;

namespace LojaVirtual.API.Models;

public partial class Produto
{
    public int IdProduto { get; set; }

    public int IdCategoria { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public decimal Preco { get; set; }

    public int? Estoque { get; set; }

    public virtual Categoria IdCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<ItensPedido> ItensPedidos { get; set; } = new List<ItensPedido>();
}
