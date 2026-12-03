using System;
using System.Collections.Generic;
using System.Text;

namespace Pedidos.Application.DTOs
{
    public record CriarPedidoItemRequest(
    Guid ProdutoId,
    int Quantidade,
    decimal ValorUnitario
);
}