using Pedidos.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pedidos.Api.DTOs
{
    public record CriarPedidoRequest(
        Guid CompradorId,
        List<CriarPedidoItemRequest> Itens
    );
}
