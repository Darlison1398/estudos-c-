using System;
using System.Collections.Generic;

namespace LojaVirtual.API.Models;

public partial class Pagamento
{
    public int IdPagamento { get; set; }

    public int IdPedido { get; set; }

    public decimal Valor { get; set; }

    public string FormaPagamento { get; set; } = null!;

    public DateTime? DataPagamento { get; set; }

    public string? Status { get; set; }

    public virtual Pedido IdPedidoNavigation { get; set; } = null!;
}
