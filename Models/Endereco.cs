using System;
using System.Collections.Generic;

namespace LojaVirtual.API.Models;

public partial class Endereco
{
    public int IdEndereco { get; set; }

    public int IdCliente { get; set; }

    public string Rua { get; set; } = null!;

    public string? Numero { get; set; }

    public string Cidade { get; set; } = null!;

    public string? Estado { get; set; }

    public string? Cep { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
