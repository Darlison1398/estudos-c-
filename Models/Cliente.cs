using System;
using System.Collections.Generic;

namespace LojaVirtual.API.Models;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Telefone { get; set; }

    public DateTime? DataCadastro { get; set; }

    public virtual ICollection<Endereco> Enderecos { get; set; } = new List<Endereco>();

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
